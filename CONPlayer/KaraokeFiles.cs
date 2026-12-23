using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;

public sealed class KaraokeFiles
{
    public string AudioPath { get; private set; }
    public string CDGPath { get; private set; }
    public string DisplayName { get; private set; }

    private const long MaxAudioSize = 128L * 1024 * 1024;
    private const long MaxCDGSize = 32L * 1024 * 1024;

    public static KaraokeFiles Prepare(
        string input,
        string workspace,
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        if (!File.Exists(input))
            throw new FileNotFoundException(
                "Karaoke file not found.", input);

        Directory.CreateDirectory(workspace);

        string extension =
            Path.GetExtension(input).ToLowerInvariant();

        switch (extension)
        {
            case ".zip":
                return PrepareZip(input, workspace, token);

            case ".cdg":
            case ".mp3":
                return PrepareLooseFiles(input, workspace, token);

            default:
                throw new NotSupportedException(
                    "Unsupported karaoke file: " + extension);
        }
    }

    private static KaraokeFiles PrepareLooseFiles(
        string input,
        string workspace,
        CancellationToken token)
    {
        string mp3 = Path.ChangeExtension(input, ".mp3");
        string cdg = Path.ChangeExtension(input, ".cdg");

        if (!File.Exists(mp3) || !File.Exists(cdg))
        {
            throw new InvalidDataException(
                "A matching MP3 and CDG file are required.");
        }

        var result = new KaraokeFiles
        {
            AudioPath = Path.Combine(workspace, "backing.mp3"),
            CDGPath = Path.Combine(workspace, "karaoke.cdg"),
            DisplayName = Path.GetFileNameWithoutExtension(cdg)
        };

        using (var stream = File.OpenRead(mp3))
        {
            CopyFile(
                stream,
                result.AudioPath,
                MaxAudioSize,
                token);
        }

        using (var stream = File.OpenRead(cdg))
        {
            CopyFile(
                stream,
                result.CDGPath,
                MaxCDGSize,
                token);
        }

        return result;
    }

    private static KaraokeFiles PrepareZip(
        string input,
        string workspace,
        CancellationToken token)
    {
        using (var stream = File.OpenRead(input))
        using (var archive = new ZipArchive(
            stream, ZipArchiveMode.Read))
        {
            var audioEntries = archive.Entries
                .Where(e => HasExtension(e, ".mp3"))
                .ToList();

            var cdgEntries = archive.Entries
                .Where(e => HasExtension(e, ".cdg"))
                .ToList();

            var pairs =
                (from cdg in cdgEntries
                 from audio in audioEntries
                 where string.Equals(
                     GetEntryStem(cdg),
                     GetEntryStem(audio),
                     StringComparison.OrdinalIgnoreCase)
                 select new
                 {
                     Audio = audio,
                     CDG = cdg
                 }).ToList();

            if (pairs.Count != 1)
            {
                throw new InvalidDataException(
                    "The ZIP must contain one matching MP3/CDG pair.");
            }

            var pair = pairs[0];

            if (pair.Audio.Length > MaxAudioSize ||
                pair.CDG.Length > MaxCDGSize)
            {
                throw new InvalidDataException(
                    "Karaoke files exceed the supported size.");
            }

            var result = new KaraokeFiles
            {
                AudioPath = Path.Combine(
                    workspace, "backing.mp3"),

                CDGPath = Path.Combine(
                    workspace, "karaoke.cdg"),

                DisplayName =
                    Path.GetFileNameWithoutExtension(
                        pair.CDG.FullName.Replace('\\', '/'))
            };

            using (var audio = pair.Audio.Open())
            {
                CopyFile(
                    audio,
                    result.AudioPath,
                    MaxAudioSize,
                    token);
            }

            using (var cdg = pair.CDG.Open())
            {
                CopyFile(
                    cdg,
                    result.CDGPath,
                    MaxCDGSize,
                    token);
            }

            return result;
        }
    }

    private static bool HasExtension(
        ZipArchiveEntry entry,
        string extension)
    {
        return entry.FullName.EndsWith(
            extension,
            StringComparison.OrdinalIgnoreCase);
    }

    private static string GetEntryStem(ZipArchiveEntry entry)
    {
        string name = entry.FullName.Replace('\\', '/');

        int dot = name.LastIndexOf('.');

        return dot >= 0
            ? name.Substring(0, dot)
            : name;
    }

    private static void CopyFile(
        Stream source,
        string destination,
        long maxBytes,
        CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var buffer = new byte[65536];
        long total = 0;

        using (var output = new FileStream(
            destination,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None))
        {
            int read;

            while ((read = source.Read(
                buffer, 0, buffer.Length)) > 0)
            {
                token.ThrowIfCancellationRequested();

                total += read;

                if (total > maxBytes)
                {
                    throw new InvalidDataException(
                        "Karaoke file exceeds the supported size.");
                }

                output.Write(buffer, 0, read);
            }
        }
    }
}