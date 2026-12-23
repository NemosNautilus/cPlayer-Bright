using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using Un4seen.Bass;

namespace cPlayer
{
    internal sealed class PreparedSong : IDisposable
    {
        private int disposed;
        public Dictionary<string, Func<int>> AudioStreamFactories { get; }
    = new Dictionary<string, Func<int>>(
        StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, int> preparedStreams
    = new Dictionary<string, int>(
        StringComparer.OrdinalIgnoreCase);

        public void AddPreparedStream(string path, int stream)
        {
            preparedStreams.Add(path, stream);
        }

        public bool TryPeekPreparedStream(string path, out int stream)
        {
            return preparedStreams.TryGetValue(path, out stream);
        }

        public bool TryTakePreparedStream(string path, out int stream)
        {
            if (!preparedStreams.TryGetValue(path, out stream))
                return false;

            preparedStreams.Remove(path);

            return true;
        }

        public string MetadataPath { get; set; } = "";
        // Original playlist entry and identity
        public Song Entry { get; }
        public string Location { get; }
        public int DTAIndex { get; }

        // Private temporary directory owned by this preparation
        public string Workspace { get; }

        // Song information
        public SongData Metadata { get; set; }
        public double BPM { get; set; }

        // Audio
        public string AudioFolder { get; set; } = "";
        public string[] AudioFiles { get; set; } = Array.Empty<string>();
        public byte[] AudioData { get; set; } = Array.Empty<byte>();

        // MIDI and visuals
        public string MidiPath { get; set; } = "";
        public string AlbumArtPath { get; set; } = "";
        public string BlurredArtPath { get; set; } = "";
        public string VideoPath { get; set; } = "";

        public ProInstrumentTrack ProGuitar { get; set; }
        public ProInstrumentTrack ProBass { get; set; }
        public ProInstrumentTrack ProRhythm { get; set; }
        public ISynchronizedVisual SynchronizedVisual { get; set; }
        // Playback boundaries in seconds
        public double IntroSilence { get; set; }
        public double OutroSilence { get; set; }

        public PreparedSong(Song song)
        {
            Entry = song ?? throw new ArgumentNullException(nameof(song));

            Location = song.Location;
            DTAIndex = song.DTAIndex;
            BPM = song.BPM;

            Workspace = Path.Combine(
                Path.GetTempPath(),
                "cPlayer",
                "Prepared",
                Guid.NewGuid().ToString("N"));
        }

        public bool Matches(Song song)
        {
            return Volatile.Read(ref disposed) == 0 &&
                   ReferenceEquals(Entry, song) &&
                   DTAIndex == song.DTAIndex &&
                   string.Equals(Location, song.Location,
                       StringComparison.OrdinalIgnoreCase);
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref disposed, 1) != 0)
                return;

            foreach (var stream in preparedStreams.Values)
            {
                Bass.BASS_StreamFree(stream);
            }

            preparedStreams.Clear();
            AudioStreamFactories.Clear();
            SynchronizedVisual?.Dispose();
            SynchronizedVisual = null;
            try
            {
                if (Directory.Exists(Workspace))
                {
                    Directory.Delete(Workspace, true);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Prepared song cleanup failed: " + ex);
            }
        }
    }
}