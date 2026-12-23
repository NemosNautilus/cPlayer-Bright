using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

public interface ISynchronizedVisual : IDisposable
{
    void Draw(
        Graphics graphics,
        Size renderSize,
        double playbackSeconds);
}

public sealed class CDGRenderer : ISynchronizedVisual
{
    public const int Width = 300;
    public const int Height = 216;
    public const int PacketsPerSecond = 300;

    private const int PacketSize = 24;

    private readonly byte[] _data;
    private readonly byte[] _pixels = new byte[Width * Height];
    private readonly byte[] _scratch = new byte[Width * Height];

    private readonly int[] _palette = new int[16];
    private readonly byte[] _transparency = new byte[16];
    private readonly int[] _argb = new int[16];

    private readonly int[] _renderPixels = new int[Width * Height];

    private readonly Bitmap _bitmap;

    private Color _backgroundColor = Color.Black;
    private int _nextPacket;
    private int _borderColor;
    private int _horizontalOffset;
    private int _verticalOffset;

    private const int ScaledWidth = Width * 2;
    private const int ScaledHeight = Height * 2;

    private readonly int[] _scaledPixels =
        new int[ScaledWidth * ScaledHeight];

    private bool _dirty = true;
    private bool _disposed;

    public int PacketCount => _data.Length / PacketSize;

    public double DurationSeconds =>
        PacketCount / (double)PacketsPerSecond;

    public CDGRenderer(string path)
        : this(File.ReadAllBytes(path))
    {
    }

    public CDGRenderer(byte[] data)
    {
        if (data == null || data.Length < PacketSize)
            throw new InvalidDataException("Invalid CDG data.");

        _data = data;

        _bitmap = new Bitmap(
            ScaledWidth,
            ScaledHeight,
            PixelFormat.Format32bppArgb);

        Reset();
    }

    private void UpdateBackgroundColor()
    {
        var counts = new int[16];

        for (int y = 12; y < Height - 12; y++)
        {
            int row = (y + _verticalOffset) * Width;

            counts[_pixels[row + 6 + _horizontalOffset]]++;
            counts[_pixels[row + Width - 7 + _horizontalOffset]]++;
        }

        int dominant = 0;

        for (int i = 1; i < counts.Length; i++)
        {
            if (counts[i] > counts[dominant])
                dominant = i;
        }

        _backgroundColor = Color.FromArgb(
            _palette[dominant] | unchecked((int)0xFF000000));
    }

    private void ScalePixels()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int center = _renderPixels[y * Width + x];

                int above = _renderPixels[
                    Math.Max(0, y - 1) * Width + x];

                int below = _renderPixels[
                    Math.Min(Height - 1, y + 1) * Width + x];

                int left = _renderPixels[
                    y * Width + Math.Max(0, x - 1)];

                int right = _renderPixels[
                    y * Width + Math.Min(Width - 1, x + 1)];

                int topLeft = center;
                int topRight = center;
                int bottomLeft = center;
                int bottomRight = center;

                if (above != below && left != right)
                {
                    if (left == above)
                        topLeft = left;

                    if (above == right)
                        topRight = right;

                    if (left == below)
                        bottomLeft = left;

                    if (below == right)
                        bottomRight = right;
                }

                int index = y * 2 * ScaledWidth + x * 2;

                _scaledPixels[index] = topLeft;
                _scaledPixels[index + 1] = topRight;

                _scaledPixels[index + ScaledWidth] = bottomLeft;
                _scaledPixels[index + ScaledWidth + 1] = bottomRight;
            }
        }
    }

    public void Reset()
    {
        Array.Clear(_pixels, 0, _pixels.Length);
        Array.Clear(_palette, 0, _palette.Length);
        Array.Clear(_transparency, 0, _transparency.Length);

        _nextPacket = 0;
        _borderColor = 0;
        _horizontalOffset = 0;
        _verticalOffset = 0;

        UpdatePalette();
        _dirty = true;
    }

    public void Seek(double seconds)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CDGRenderer));

        if (double.IsNaN(seconds))
            return;

        seconds = Math.Max(
            0.0,
            Math.Min(seconds, DurationSeconds));

        int target = (int)Math.Min(
            PacketCount,
            Math.Floor(seconds * PacketsPerSecond) + 1);

        // CDG instructions depend on earlier instructions.
        // Seeking backward requires reconstructing the state.
        if (target < _nextPacket)
            Reset();

        while (_nextPacket < target)
        {
            ProcessPacket(_nextPacket * PacketSize);
            _nextPacket++;
        }
    }

    private void ProcessPacket(int offset)
    {
        int command = _data[offset] & 0x3F;

        if (command != 0x09)
            return;

        int instruction = _data[offset + 1] & 0x3F;
        int d = offset + 4;

        switch (instruction)
        {
            case 1:
                MemoryPreset(d);
                break;

            case 2:
                BorderPreset(d);
                break;

            case 6:
                TileBlock(d, false);
                break;

            case 20:
                Scroll(d, false);
                break;

            case 24:
                Scroll(d, true);
                break;

            case 28:
                DefineTransparency(d);
                break;

            case 30:
                LoadPalette(d, 0);
                break;

            case 31:
                LoadPalette(d, 8);
                break;

            case 38:
                TileBlock(d, true);
                break;
        }
    }

    private void MemoryPreset(int d)
    {
        int repeat = _data[d + 1] & 0x0F;

        if (repeat != 0)
            return;

        byte color = (byte)(_data[d] & 0x0F);

        for (int i = 0; i < _pixels.Length; i++)
            _pixels[i] = color;

        _horizontalOffset = 0;
        _verticalOffset = 0;

        _dirty = true;
    }

    private void BorderPreset(int d)
    {
        _borderColor = _data[d] & 0x0F;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (x < 6 || x >= Width - 6 ||
                    y < 12 || y >= Height - 12)
                {
                    _pixels[y * Width + x] =
                        (byte)_borderColor;
                }
            }
        }

        _dirty = true;
    }

    private void TileBlock(int d, bool xor)
    {
        int color0 = _data[d] & 0x0F;
        int color1 = _data[d + 1] & 0x0F;

        int y = (_data[d + 2] & 0x1F) * 12;
        int x = (_data[d + 3] & 0x3F) * 6;

        if (x + 6 > Width || y + 12 > Height)
            return;

        for (int row = 0; row < 12; row++)
        {
            int bits = _data[d + 4 + row] & 0x3F;
            int index = (y + row) * Width + x;

            for (int col = 0; col < 6; col++)
            {
                int color = (bits & (1 << (5 - col))) != 0
                    ? color1
                    : color0;

                if (xor)
                    _pixels[index + col] ^= (byte)color;
                else
                    _pixels[index + col] = (byte)color;
            }
        }

        _dirty = true;
    }

    private void LoadPalette(int d, int start)
    {
        for (int i = 0; i < 8; i++)
        {
            int value =
                ((_data[d + i * 2] & 0x3F) << 6) |
                (_data[d + i * 2 + 1] & 0x3F);

            int r = ((value >> 8) & 0x0F) * 17;
            int g = ((value >> 4) & 0x0F) * 17;
            int b = (value & 0x0F) * 17;

            _palette[start + i] =
                (r << 16) | (g << 8) | b;
        }

        UpdatePalette();
        _dirty = true;
    }

    private void DefineTransparency(int d)
    {
        for (int i = 0; i < 16; i++)
        {
            _transparency[i] =
                (byte)(_data[d + i] & 0x3F);
        }

        UpdatePalette();
        _dirty = true;
    }

    private void UpdatePalette()
    {
        for (int i = 0; i < 16; i++)
        {
            int alpha =
                (63 - _transparency[i]) * 255 / 63;

            _argb[i] = (alpha << 24) | _palette[i];
        }
    }

    private void Scroll(int d, bool copy)
    {
        byte color = (byte)(_data[d] & 0x0F);

        int h = _data[d + 1];
        int v = _data[d + 2];

        _horizontalOffset = Math.Min(h & 0x07, 5);
        _verticalOffset = Math.Min(v & 0x0F, 11);

        int hCommand = (h >> 4) & 0x03;
        int vCommand = (v >> 4) & 0x03;

        int dx = hCommand == 1 ? 6 :
                 hCommand == 2 ? -6 : 0;

        int dy = vCommand == 1 ? 12 :
                 vCommand == 2 ? -12 : 0;

        if (dx != 0 || dy != 0)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    int sx = x - dx;
                    int sy = y - dy;

                    if (copy)
                    {
                        sx = (sx + Width) % Width;
                        sy = (sy + Height) % Height;
                    }

                    bool valid =
                        sx >= 0 && sx < Width &&
                        sy >= 0 && sy < Height;

                    _scratch[y * Width + x] = valid
                        ? _pixels[sy * Width + sx]
                        : color;
                }
            }

            Buffer.BlockCopy(
                _scratch, 0,
                _pixels, 0,
                _pixels.Length);
        }

        _dirty = true;
    }

    private void UpdateBitmap()
    {
        if (!_dirty)
            return;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                bool border =
                    x < 6 || x >= Width - 6 ||
                    y < 12 || y >= Height - 12;

                int color;

                if (_horizontalOffset == 0 && _verticalOffset == 0)
                {
                    color = _pixels[y * Width + x];
                }
                else
                {
                    color = border
                        ? _borderColor
                        : _pixels[
                            (y + _verticalOffset) * Width +
                            x + _horizontalOffset];
                }

                _renderPixels[y * Width + x] = _argb[color];
            }
        }

        UpdateBackgroundColor();
        ScalePixels();

        var bits = _bitmap.LockBits(
            new Rectangle(0, 0, ScaledWidth, ScaledHeight),
            ImageLockMode.WriteOnly,
            PixelFormat.Format32bppArgb);

        try
        {
            for (int y = 0; y < ScaledHeight; y++)
            {
                Marshal.Copy(
                    _scaledPixels,
                    y * ScaledWidth,
                    IntPtr.Add(bits.Scan0, y * bits.Stride),
                    ScaledWidth);
            }
        }
        finally
        {
            _bitmap.UnlockBits(bits);
        }

        _dirty = false;
    }

    public void Draw(
        Graphics graphics,
        Size renderSize,
        double playbackSeconds)
    {
        if (renderSize.Width <= 0 || renderSize.Height <= 0)
            return;

        Seek(playbackSeconds);
        UpdateBitmap();

        graphics.Clear(_backgroundColor);

        // Preserve the original television aspect ratio.
        const float aspectRatio = 4f / 3f;

        float width = renderSize.Width;
        float height = width / aspectRatio;

        if (height > renderSize.Height)
        {
            height = renderSize.Height;
            width = height * aspectRatio;
        }

        var destination = new RectangleF(
            (renderSize.Width - width) / 2f,
            (renderSize.Height - height) / 2f,
            width,
            height);

        var state = graphics.Save();

        try
        {
            graphics.InterpolationMode =
                InterpolationMode.HighQualityBilinear;

            graphics.PixelOffsetMode =
                PixelOffsetMode.Half;

            graphics.CompositingMode =
                CompositingMode.SourceOver;

            graphics.DrawImage(
            _bitmap,
            destination,
            new RectangleF(
                0, 0, ScaledWidth, ScaledHeight),
            GraphicsUnit.Pixel);
        }
        finally
        {
            graphics.Restore(state);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _bitmap.Dispose();
    }
}