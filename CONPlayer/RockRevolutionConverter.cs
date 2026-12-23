using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using NAudio.Midi;

public static class RockRevolutionConverter
{
    public static string ConvertExpert(string lua, string folder)
    {
        string root = Path.ChangeExtension(lua, null);

        var control = new MidiFile(root + "_control.mid", false);

        int ppq = control.DeltaTicksPerQuarterNote;

        var midi = new MidiEventCollection(1, ppq);

        long end = control.Events[0].Max(e => e.AbsoluteTime);

        void AddTrack(string name, IEnumerable<MidiEvent> events)
        {
            var track = new List<MidiEvent>
            {
                new TextEvent(name, MetaEventType.SequenceTrackName, 0)
            };

            track.AddRange(events
                .OrderBy(e => e.AbsoluteTime)
                .ThenBy(e => e.CommandCode == MidiCommandCode.NoteOff
                    ? 0 : 1));

            end = Math.Max(end, track.Last().AbsoluteTime);

            track.Add(new MetaEvent(MetaEventType.EndTrack, 0, end));

            midi.AddTrack(track);
        }

        // Preserve original tempo map and time signatures
        AddTrack("TEMPO", control.Events[0].Where(e =>
            e is TempoEvent || e is TimeSignatureEvent));

        foreach (string part in new[] { "guitar", "bass", "drums" })
        {
            var src = new MidiFile(
                root + "_" + part + "_05.mid", false);

            if (src.DeltaTicksPerQuarterNote != ppq)
                throw new InvalidDataException(
                    "Timing mismatch: " + part);

            var notes = new List<MidiEvent>();
            var used = new HashSet<long>();

            void Put(long tick, int pitch, int length)
            {
                if (!used.Add(tick * 128 + pitch)) return;

                var n = new NoteOnEvent(
                    tick, 1, pitch, 100, Math.Max(1, length));

                notes.Add(n);
                notes.Add(n.OffEvent);
            }

            // Indexed by NAudio's one-based MIDI channels
            int[] lanes = { 0, 100, 98, 96, 97, 100, 99, 98 };
            var drumTimes = part == "drums"
                ? DrumTimes(src.Events[0], ppq)
                : null;

            foreach (var n in src.Events[0]
                .OfType<NoteOnEvent>()
                .OrderByDescending(x => x.Channel))
            {
                if (n.Velocity == 0) continue;

                int p = n.NoteNumber;
                long t = n.AbsoluteTime;
                
                // Rock Revolution freestyle solo sections
                if (p == 127 &&
                    n.Channel == 1 &&
                    part != "bass" &&
                    n.OffEvent != null &&
                    n.NoteLength >= ppq)
                {
                    Put(t, 103, n.NoteLength);
                    continue;
                }

                if (part == "drums")
                {
                    if (p < 48 || p >= 120 || n.Channel > 7) continue;

                    // Correct humanized drum timing
                    t = drumTimes[n.AbsoluteTime];

                    int lane = lanes[n.Channel];

                    // Prevent duplicate hits from the same instrument
                    if (!used.Add(t * 128 + n.Channel)) continue;

                    // Resolve collisions when reducing seven lanes
                    // to the Rock Band drum layout
                    if (used.Contains(t * 128 + lane))
                    {
                        lane = new[] { 99, 98, 100 }
                            .FirstOrDefault(x =>
                                !used.Contains(t * 128 + x));

                        if (lane == 0) continue;
                    }

                    Put(t, lane, 1);

                    // Pro Drums tom markers: 110, 111, 112
                    if (n.Channel <= 2)
                    {
                        Put(t, lane + 12, 1);
                    }
                }
                else
                {
                    // Guitar and bass
                    bool hopo = p >= 60 && p <= 64;

                    if (hopo) p -= 12;

                    if (p < 48 || p > 52) continue;

                    Put(t, p + 48,
                        n.OffEvent == null ? 1 : n.NoteLength);

                    // Force HOPO
                    if (hopo)
                    {
                        Put(t, 101, 1);
                    }
                }
            }
            // Recover freestyle drum fills from channel 9
            if (part == "drums")
            {
                var hits = src.Events[0]
                    .OfType<NoteOnEvent>()
                    .Where(n => n.Velocity > 0)
                    .ToList();

                // Identify sustained fill markers
                var fills = hits
                    .Where(n => n.Channel <= 7 &&
                                n.NoteNumber < 24 &&
                                n.OffEvent != null &&
                                n.NoteLength >= ppq / 2)
                    .GroupBy(n => n.AbsoluteTime)
                    .Select(g => new
                    {
                        Start = g.Key,
                        End = g.Max(n => n.OffEvent.AbsoluteTime)
                    });

                foreach (var fill in fills)
                {
                    foreach (var n in hits
                        .Where(x => x.Channel == 9 &&
                                    x.AbsoluteTime >= fill.Start &&
                                    x.AbsoluteTime < fill.End)
                        .OrderBy(x => x.NoteNumber))
                    {
                        int lane;
                        bool tom = false;

                        switch (n.NoteNumber)
                        {
                            case 72: // Kick
                                lane = 96;
                                break;

                            case 74: // Snare
                                lane = 97;
                                break;

                            case 77: // Floor tom
                            case 79: // Low tom
                                lane = 100;
                                tom = true;
                                break;

                            case 81: // Mid tom
                                lane = 99;
                                tom = true;
                                break;

                            case 83: // High tom
                                lane = 98;
                                tom = true;
                                break;

                            case 78: // Closed hi-hat
                            case 80: // Semi-open hi-hat
                            case 82: // Open hi-hat
                                lane = 98;
                                break;

                            case 85: // Ride
                            case 87: // Ride bell
                                lane = 99;
                                break;

                            case 90: // Crash
                            case 92: // Crash
                                lane = 100;
                                break;

                            default:
                                continue;
                        }

                        long tick = n.AbsoluteTime;

                        // Quantize nearby sixteenth notes
                        int step = ppq / 4;
                        long grid = (tick + step / 2) / step * step;

                        if (Math.Abs(grid - tick) <= ppq / 24 &&
                            grid >= fill.Start &&
                            grid < fill.End)
                        {
                            tick = grid;
                        }

                        // Avoid duplicate notes
                        if (used.Contains(tick * 128 + lane))
                            continue;

                        // Maximum of two hands, plus kick
                        if (lane != 96 && Enumerable.Range(97, 4)
                            .Count(p => used.Contains(tick * 128 + p)) >= 2)
                        {
                            continue;
                        }

                        Put(tick, lane, 1);

                        // Pro Drums tom marker
                        if (tom)
                        {
                            Put(tick, lane + 12, 1);
                        }
                    }
                }
            }
            AddTrack("PART " + part.ToUpperInvariant(), notes);
        }

        AddTrack("EVENTS", new[]
        {
            new TextEvent("[end]", MetaEventType.TextEvent, end)
        });

        string output = Path.Combine(folder,
            Guid.NewGuid().ToString("N") + ".mid");

        MidiFile.Export(output, midi);

        return output;
    }

    private static Dictionary<long, long> DrumTimes(
    IEnumerable<MidiEvent> events, int ppq)
    {
        var map = new Dictionary<long, long>();

        var hits = events.OfType<NoteOnEvent>()
            .Where(n => n.Velocity > 0 &&
                        n.Channel <= 7 &&
                        n.NoteNumber >= 48 &&
                        n.NoteNumber < 120)
            .GroupBy(n => n.AbsoluteTime)
            .OrderBy(g => g.Key)
            .ToList();

        int window = ppq / 24; // 20 ticks at 480 PPQ
        int step = ppq / 4;    // Sixteenth notes

        long previous = -1;

        for (int i = 0; i < hits.Count;)
        {
            long first = hits[i].Key;

            int mask = 0;
            int hands = 0;
            int j = i;

            // Group notes intended to be played together
            while (j < hits.Count && hits[j].Key - first <= window)
            {
                int bits = 0;

                foreach (var n in hits[j])
                {
                    bits |= 1 << n.Channel;
                }

                // Channel 3 is the kick pedal
                int count = hits[j]
                    .Select(n => n.Channel)
                    .Distinct()
                    .Count(c => c != 3);

                // Avoid merging repeated hits or creating
                // impossible three-handed combinations
                if (j > i &&
                    ((bits & mask) != 0 || hands + count > 2))
                {
                    break;
                }

                mask |= bits;
                hands += count;
                j++;
            }

            long center = (first + hits[j - 1].Key) / 2;

            long grid = (center + step / 2) / step * step;

            // Only quantize if every note is within tolerance
            long target = grid >= hits[j - 1].Key - window &&
                          grid <= first + window
                ? grid
                : center;

            // Preserve event ordering
            if (target <= previous ||
                (j < hits.Count && target >= hits[j].Key))
            {
                target = center;
            }

            previous = target;

            while (i < j)
            {
                map[hits[i++].Key] = target;
            }
        }

        return map;
    }
}