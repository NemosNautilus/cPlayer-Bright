using System;
using System.Collections.Generic;
using System.Linq;

namespace cPlayer
{
    public sealed class SongQueue<T> where T : class
    {
        private readonly Random random = new Random();
        private readonly HashSet<T> played = new HashSet<T>();

        private T queued;
        private bool newRound;

        public void Reset()
        {
            played.Clear();
            Invalidate();
        }

        public void Invalidate()
        {
            queued = null;
            newRound = false;
        }

        public void SetPlayed(T song, bool value)
        {
            if (value)
                played.Add(song);
            else
                played.Remove(song);

            Invalidate();
        }

        public void Started(T song)
        {
            if (newRound && ReferenceEquals(queued, song))
                played.Clear();

            played.Add(song);
            Invalidate();
        }

        public T Peek(IList<T> rows, T current, bool shuffle)
        {
            if (rows.Count == 0)
            {
                Invalidate();
                return null;
            }

            // Normal sequential playback
            if (!shuffle)
            {
                newRound = false;

                return queued =
                    rows[(rows.IndexOf(current) + 1) % rows.Count];
            }

            // Exclude the currently playing song
            var choices = rows
                .Where(s => !ReferenceEquals(s, current))
                .ToList();

            // Single-song playlist
            if (choices.Count == 0)
                choices.Add(rows[0]);

            // Prefer songs that haven't played yet
            var pool = choices
                .Where(s => !played.Contains(s))
                .ToList();

            // All eligible songs have played
            newRound = pool.Count == 0;

            if (newRound)
                pool = choices;

            // Retain the previously selected random song
            // as long as it remains eligible
            if (queued == null || !pool.Contains(queued))
                queued = pool[random.Next(pool.Count)];

            return queued;
        }
    }
}