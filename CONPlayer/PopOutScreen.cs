/*using cPlayer.Properties;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cPlayer
{
    public partial class PopOutScreen : Form
    {
        public Image backgroundImage;
        private LibVLC _libVLC;
        public MediaPlayer _mediaPlayer;
        private VideoView videoView;
        public OverlayForm videoOverlay;
        public bool VideoIsPlaying;

        public PopOutScreen(frmMain ownerForm)
        {
            InitializeComponent();
            Core.Initialize();

            var options = new[]
            {
                //"--vout=d3d11", // Ensure Direct3D 11 is used if available
                "--no-audio", // Disable audio processing
                "--no-sub-autodetect-file", // Skip subtitle loading
                "--no-video-title-show" // Hide overlay text on videos
            };

            _libVLC = new LibVLC(options);
            _mediaPlayer = new MediaPlayer(_libVLC);
            _mediaPlayer.Volume = 0; //always muted                     

            videoView = new VideoView
            {
                Width = 256,
                Height = 256,
                MediaPlayer = _mediaPlayer,
                Dock = DockStyle.Fill
            };
            this.Controls.Add(videoView);
            CreateOverlay();

            // Hook into relevant events to keep the overlay aligned
            this.Resize += (s, e) => UpdateOverlayPosition();
            this.Move += (s, e) => UpdateOverlayPosition();
        }

        public enum VideoPathType
        {
            FromPath, FromLocation
        }

        private void CreateOverlay()
        {
            if (videoOverlay != null) return;
            videoOverlay = new OverlayForm();
            videoOverlay.Show(picVisuals);
            UpdateOverlayPosition();
        }

        private void UpdateOverlayPosition()
        {
            if (videoOverlay != null && !videoOverlay.IsDisposed)
            {
                videoOverlay.Location = Location;
                videoOverlay.ClientSize = ClientSize;
            }
        }

        private int _applyARInProgress;
        private volatile string _pendingAspectRatio;

        void ApplyFillAspectRatio()
        {
            int w = videoView.ClientSize.Width;
            int h = videoView.ClientSize.Height;
            if (w <= 0 || h <= 0) return;
            if (_mediaPlayer == null) return;

            _pendingAspectRatio = $"{w}:{h}";

            if (Interlocked.Exchange(ref _applyARInProgress, 1) == 1)
                return;

            var mp = _mediaPlayer;

            Task.Run(() =>
            {
                try
                {
                    while (true)
                    {
                        var ar = _pendingAspectRatio;
                        _pendingAspectRatio = null;
                        if (string.IsNullOrEmpty(ar)) break;

                        try { mp.AspectRatio = ar; } catch { }
                        try { mp.Scale = 0; } catch { }
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref _applyARInProgress, 0);

                    // If something came in after we released, run again
                    if (!string.IsNullOrEmpty(_pendingAspectRatio))
                        BeginInvoke((Action)(ApplyFillAspectRatio));
                }
            });
        }

        private Media _currentMedia;
        private string _currentVideoPath;
        private VideoPathType _currentVideoType;
        public void StartVideoPlayback(string videoPath, VideoPathType pathType, long videoTime)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => StartVideoPlayback(videoPath, pathType, videoTime)));
                return;
            }

            if (_mediaPlayer == null || string.IsNullOrEmpty(videoPath)) return;

            // If already playing this video, just seek
            if (_currentVideoPath == videoPath && _currentVideoType == pathType && _mediaPlayer.Media != null)
            {
                videoView.Visible = true;
                if (_mediaPlayer.IsSeekable) _mediaPlayer.Time = videoTime;
                if (!_mediaPlayer.IsPlaying) _mediaPlayer.Play();
                VideoIsPlaying = true;
                return;
            }

            // UI bits first (cheap)
            ApplyFillAspectRatio();
            videoView.Visible = true;
            videoView.BringToFront();

            // Capture references for the background work
            var mp = _mediaPlayer;
            var lib = _libVLC;
            var vp = videoPath;
            var vt = pathType;
            var t = videoTime;

            Task.Run(() =>
            {
                // New video: stop then set new Media (OFF the UI thread)
                try { mp.Stop(); } catch { }

                try
                {
                    // Dispose previous media (safe-ish to do here)
                    try { _currentMedia?.Dispose(); } catch { }
                    _currentMedia = null;

                    var from = (vt == VideoPathType.FromPath) ? FromType.FromPath : FromType.FromLocation;

                    // Create + assign new media (keep it alive via _currentMedia field)
                    var media = new Media(lib, vp, from, "input-repeat=1000");
                    _currentMedia = media;

                    try { mp.Media = media; } catch { }

                    try { mp.Play(); } catch { }

                    // Seek after play (often more reliable)
                    try
                    {
                        if (mp.IsSeekable)
                            mp.Time = t;
                    }
                    catch { }
                }
                catch { }

                // Update state back on the UI thread
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        _currentVideoPath = vp;
                        _currentVideoType = vt;
                        VideoIsPlaying = true;
                    }));
                }
                catch { }
            });
        }

        private int _stopInProgress;
        public void StopVideoPlayback(bool stop = true)
        {
            if (Interlocked.Exchange(ref _stopInProgress, 1) == 1)
                return;

            var mp = _mediaPlayer;
            if (mp == null) { _stopInProgress = 0; return; }

            ClearOverlayFrame();
            ChangeVisualsImage(Resources.logo);
            videoView.Visible = false;
            VideoIsPlaying = false;

            Task.Run(() =>
            {
                try
                {
                    if (stop)
                    {
                        try { mp.Media = null; } catch { }
                        try { mp.Stop(); } catch { }
                    }
                    else
                    {
                        try { mp.Pause(); } catch { }
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref _stopInProgress, 0);
                }
            });
        }

        public void ClearOverlayFrame()
        {
            if (videoOverlay == null) return;

            // Create a transparent bitmap and push it through the same pipeline
            using (var bmp = new Bitmap(picVisuals.Width, picVisuals.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                try
                {
                    videoOverlay.UpdateVisuals(bmp);
                }
                catch
                { }
            }
        }

        public void ChangeBackgroundImage(Image image, bool zoom = false)
        {
            if (!ReferenceEquals(picVisuals.BackgroundImage, image))
            {
                picVisuals.BackgroundImage = image;
            }
            picVisuals.Invalidate();
            if (zoom)
            {
                picVisuals.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                picVisuals.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        public void ChangeVisualsImage(Image image)
        {
            if (!ReferenceEquals(picVisuals.Image, image))
            {
                picVisuals.Image = image;
            }
            picVisuals.Invalidate();
        }

        public Size RenderSize()
        {
            return picVisuals.ClientSize;
        }

        public Rectangle PictureBounds()
        {
            return picVisuals.Bounds;
        }

        public void ChangeBackgroundColor(Color color)
        {
            picVisuals.BackColor = color;
        }

        public void InvalidateVisuals()
        {
            picVisuals.Invalidate();
        }
    }
}*/
using cPlayer.Properties;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cPlayer
{
    public partial class PopOutScreen : Form
    {
        public Image backgroundImage;
        private LibVLC _libVLC;
        public MediaPlayer _mediaPlayer;
        private VideoView videoView;
        public OverlayForm videoOverlay;
        public bool VideoIsPlaying;

        // VLC media ownership
        private Media _currentVlcMedia;
        private string _currentVideoPath;
        private VideoPathType _currentVideoType;

        // Serialized VLC operation queue
        private readonly object _vlcQueueLock = new object();
        private Task _vlcQueue = Task.CompletedTask;

        public PopOutScreen(frmMain ownerForm)
        {
            InitializeComponent();
            Core.Initialize();

            var options = new[]
            {
                "--no-audio",
                "--no-sub-autodetect-file",
                "--no-video-title-show"
            };

            _libVLC = new LibVLC(options);
            _mediaPlayer = new MediaPlayer(_libVLC);
            _mediaPlayer.Volume = 0;

            videoView = new VideoView
            {
                Width = 256,
                Height = 256,
                MediaPlayer = _mediaPlayer,
                Dock = DockStyle.Fill
            };

            this.Controls.Add(videoView);
            CreateOverlay();

            this.Resize += (s, e) =>
            {
                UpdateOverlayPosition();
                ApplyFillAspectRatio();
            };

            this.Move += (s, e) => UpdateOverlayPosition();
        }

        public enum VideoPathType
        {
            FromPath,
            FromLocation
        }

        private void QueueVlcOperation(Action operation)
        {
            lock (_vlcQueueLock)
            {
                _vlcQueue = _vlcQueue.ContinueWith(
                    previous =>
                    {
                        try
                        {
                            operation();
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine(
                                "PopOutScreen LibVLC: " + ex.ToString());
                        }
                    },
                    CancellationToken.None,
                    TaskContinuationOptions.None,
                    TaskScheduler.Default);
            }
        }

        private void CreateOverlay()
        {
            if (videoOverlay != null) return;

            videoOverlay = new OverlayForm();
            videoOverlay.Show(picVisuals);
            UpdateOverlayPosition();
        }

        private void UpdateOverlayPosition()
        {
            if (videoOverlay != null && !videoOverlay.IsDisposed)
            {
                videoOverlay.Location = Location;
                videoOverlay.ClientSize = ClientSize;
            }
        }

        private void ApplyFillAspectRatio()
        {
            if (_mediaPlayer == null || videoView == null)
                return;

            if (InvokeRequired)
            {
                BeginInvoke((Action)ApplyFillAspectRatio);
                return;
            }

            int w = videoView.ClientSize.Width;
            int h = videoView.ClientSize.Height;

            if (w <= 0 || h <= 0)
                return;

            string ar = $"{w}:{h}";

            QueueVlcOperation(() =>
            {
                _mediaPlayer.AspectRatio = ar;
                _mediaPlayer.Scale = 0;
            });
        }

        // Must be called from within the VLC operation queue.
        private void ReplaceVideoMedia(
            string videoPath,
            VideoPathType pathType)
        {
            var from = pathType == VideoPathType.FromPath
                ? FromType.FromPath
                : FromType.FromLocation;

            Media newMedia = null;

            try
            {
                newMedia = new Media(
                    _libVLC,
                    videoPath,
                    from,
                    "input-repeat=1000");

                var oldMedia = _currentVlcMedia;

                _mediaPlayer.Stop();
                _mediaPlayer.Media = newMedia;

                _currentVlcMedia = newMedia;
                _currentVideoPath = videoPath;
                _currentVideoType = pathType;

                newMedia = null;

                oldMedia?.Dispose();
            }
            finally
            {
                newMedia?.Dispose();
            }
        }

        // Must be called from within the VLC operation queue.
        private void ReleaseVideoMedia()
        {
            _mediaPlayer.Stop();

            var oldMedia = _currentVlcMedia;

            _mediaPlayer.Media = null;

            _currentVlcMedia = null;
            _currentVideoPath = null;

            oldMedia?.Dispose();
        }

        // Must be called from within the VLC operation queue.
        private void PlayLoadedVideo(long videoTime)
        {
            if (_currentVlcMedia == null)
                return;

            if (!_mediaPlayer.IsPlaying)
            {
                if (!_mediaPlayer.Play())
                    return;
            }

            if (_mediaPlayer.IsSeekable)
            {
                long position = Math.Max(0, videoTime);
                long duration = _mediaPlayer.Length;

                if (duration > 0)
                    position %= duration;

                _mediaPlayer.Time = position;
            }
        }

        public void StartVideoPlayback(
            string videoPath,
            VideoPathType pathType,
            long videoTime)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() =>
                    StartVideoPlayback(videoPath, pathType, videoTime)));
                return;
            }

            if (_mediaPlayer == null ||
                string.IsNullOrEmpty(videoPath))
                return;

            videoView.Visible = true;
            videoView.BringToFront();

            VideoIsPlaying = true;

            ApplyFillAspectRatio();

            QueueVlcOperation(() =>
            {
                if (_currentVlcMedia == null ||
                    _currentVideoPath != videoPath ||
                    _currentVideoType != pathType)
                {
                    ReplaceVideoMedia(videoPath, pathType);
                }

                PlayLoadedVideo(videoTime);
            });
        }

        public void StopVideoPlayback(bool stop = true)
        {
            if (_mediaPlayer == null)
                return;

            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => StopVideoPlayback(stop)));
                return;
            }

            ClearOverlayFrame();
            ChangeVisualsImage(Resources.logo);

            videoView.Visible = false;
            VideoIsPlaying = false;

            QueueVlcOperation(() =>
            {
                if (stop)
                {
                    ReleaseVideoMedia();
                }
                else
                {
                    _mediaPlayer.SetPause(true);
                }
            });
        }

        public void PauseVideoPlayback()
        {
            if (_mediaPlayer == null)
                return;

            QueueVlcOperation(() =>
            {
                if (_mediaPlayer.State == VLCState.Playing)
                    _mediaPlayer.SetPause(true);
            });
        }

        public void ResumeVideoPlayback()
        {
            if (_mediaPlayer == null)
                return;

            QueueVlcOperation(() =>
            {
                if (_mediaPlayer.State == VLCState.Paused)
                    _mediaPlayer.SetPause(false);
            });
        }

        public void SeekVideoPlayback(long videoTime)
        {
            if (_mediaPlayer == null)
                return;

            QueueVlcOperation(() =>
            {
                if (!_mediaPlayer.IsSeekable)
                    return;

                long position = Math.Max(0, videoTime);
                long duration = _mediaPlayer.Length;

                if (duration > 0)
                    position %= duration;

                _mediaPlayer.Time = position;
            });
        }

        public void ClearOverlayFrame()
        {
            if (videoOverlay == null)
                return;

            if (picVisuals.Width <= 0 || picVisuals.Height <= 0)
                return;

            using (var bmp = new Bitmap(
                picVisuals.Width,
                picVisuals.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);

                try
                {
                    videoOverlay.UpdateVisuals(bmp);
                }
                catch { }
            }
        }

        public void ChangeBackgroundImage(Image image, bool zoom = false)
        {
            if (!ReferenceEquals(picVisuals.BackgroundImage, image))
            {
                picVisuals.BackgroundImage = image;
            }

            picVisuals.Invalidate();

            if (zoom)
            {
                picVisuals.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                picVisuals.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        public void ChangeVisualsImage(Image image)
        {
            if (!ReferenceEquals(picVisuals.Image, image))
            {
                picVisuals.Image = image;
            }

            picVisuals.Invalidate();
        }

        public Size RenderSize()
        {
            return picVisuals.ClientSize;
        }

        public Rectangle PictureBounds()
        {
            return picVisuals.Bounds;
        }

        public void ChangeBackgroundColor(Color color)
        {
            picVisuals.BackColor = color;
        }

        public void InvalidateVisuals()
        {
            picVisuals.Invalidate();
        }

        private int _videoSyncPending;

        public void SynchronizeVideo(
            long expectedTime,
            long buffer,
            bool force = false)
        {
            if (_mediaPlayer == null || !VideoIsPlaying)
                return;

            // Prevent synchronization requests from piling up.
            if (Interlocked.Exchange(ref _videoSyncPending, 1) == 1)
                return;

            QueueVlcOperation(() =>
            {
                try
                {
                    if (_currentVlcMedia == null)
                        return;

                    if (!_mediaPlayer.IsSeekable)
                        return;

                    if (!_mediaPlayer.IsPlaying &&
                        _mediaPlayer.State != VLCState.Paused)
                        return;

                    long duration = _mediaPlayer.Length;
                    long actualTime = _mediaPlayer.Time;

                    if (actualTime < 0 || expectedTime < 0)
                        return;

                    long targetTime = expectedTime;

                    // Account for looping videos.
                    if (duration > 0)
                    {
                        targetTime %= duration;
                    }

                    // Preserve existing VLC buffer compensation.
                    long adjustedTime = actualTime + buffer;

                    long difference = Math.Abs(
                        targetTime - adjustedTime);

                    // Account for crossing the loop boundary.
                    if (duration > 0)
                    {
                        difference %= duration;
                        difference = Math.Min(
                            difference, duration - difference);
                    }

                    const long toleranceMs = 150;

                    if (force || difference > toleranceMs)
                    {
                        long seekTime = expectedTime - buffer;

                        if (duration > 0)
                        {
                            seekTime =
                                ((seekTime % duration) + duration)
                                % duration;
                        }
                        else
                        {
                            seekTime = Math.Max(0, seekTime);
                        }

                        _mediaPlayer.Time = seekTime;
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref _videoSyncPending, 0);
                }
            });
        }
    }
}