# 🎵 cPlayer

![cPlayer](https://nemosnautilus.com/cplayer/v610.png)

**The Rhythm Game Music Player**

---

## About

**cPlayer** is my long-running pet project, originally started in **2014**, born from a simple idea:

> *Wouldn’t it be cool if Rock Band 3 customs could be played like regular songs?*

More than a decade later, cPlayer has evolved into a feature-rich music player, instrument chart visualizer and karaoke player supporting a wide range of rhythm games and audio formats.

cPlayer is not intended to replace the games themselves. Instead, it provides a new way to experience and enjoy your rhythm game music collection.

---

## ✨ Key Features

- Instrument chart visualizations with adjustable highway perspective
- Standard and Pro Guitar, Bass, Drums and Keys visualizations, where supported
- Pitched vocal charts and up to three-part harmonies
- Multiple karaoke visualization styles with synchronized lyric highlighting
- Independent instrument and vocal volume controls for multitrack songs
- Automatic next-song preloading during sequential and shuffled playback
- Near-seamless song transitions
- Automatic detection and optional skipping of intro and outro silence
- Automatic retrieval of missing album artwork through Apple's iTunes API
- Audio spectrum visualizations
- Synchronized music videos and animated backgrounds
- Full-screen, Focus Mode and dedicated second-screen support
- Playlist management, filtering, sorting and favorites
- Bluetooth audio/video synchronization adjustment

Feature availability varies depending on the source game and song format.

---

## 🎮 Supported Games & Formats

### 🎸 Xbox 360 — Rock Band

**Formats:** `CON` | `LIVE`

Supports songs from the Xbox 360 Rock Band series, including **The Beatles: Rock Band**.

- Individual songs and multi-song packs
- Original encrypted disc and DLC audio
- Standard instrument and vocal chart visualizations
- Pro Guitar and Pro Bass visualizations for Rock Band 3
- Multitrack audio playback and independent stem controls

Extracting audio from large packs may take longer than loading individual songs.

> 💡 It is recommended, but not required, to dePACK song packs using Nautilus' Quick Pack Editor.

---

### 🎮 PlayStation 3 — Rock Band

**Formats:** `.pkg` | `songs.dta`

- Supports extracted song folders and compatible PS3 packages
- Supports multi-song packs
- Compatible with songs produced by Nautilus' PS3 Converter
- Supports original encrypted audio, including The Beatles: Rock Band
- Native PS3 package extraction using SCEllSharp
- Standard and Pro instrument chart visualizations

Retail DLC with encrypted MIDI files may require the corresponding RAP license files in the `bin/raps` folder.

Custom songs using supported KLIC encryption are also supported.

---

### 🎮 Wii — Rock Band

**Formats:** `songs.dta`

- Supports nested song folder structures
- Supports individual songs and multi-song packs
- Compatible with songs produced by Nautilus' Wii Converter
- Instrument chart and karaoke visualizations

#### Audio Support

- ✔️ MOGG audio
- ❌ BINK audio

---

### 🎮 PlayStation 4 — Rock Band 4

**Formats:** `.songdta_ps4` | `.pkg` (FPKG)

- Supports extracted Rock Band 4 song files
- Supports individual songs packaged as FPKG files
- Native PS4 package extraction
- Expanded compatibility with multiple PS4 MIDI format revisions
- Instrument chart and karaoke visualizations
- Multitrack audio playback

Multi-song FPKG packages can be depacked using Nautilus' Quick Pack Editor.

---

### 🖥️ PC — YARG / Clone Hero / Sound System / Fret Smasher

**Formats:** `songs.dta` | `.yargsong` | `song.ini` | `.sng`

- Supports loose folder songs and single-file packages
- Supports MIDI-based and `.chart`-based songs
- Supports encrypted YARG audio, including `yarg_mogg` files
- Instrument chart and karaoke visualizations
- Pro instrument visualizations where supported
- Automatic extraction and playback of embedded music videos
- Support for keyboard audio stems
- Improved pitched vocal visualization for Sound System songs

Songs from older games such as Phase Shift, Frets on Fire and FoFiX may also work, but these games are not explicitly supported.

---

### 🖥️ PC — Fortnite Festival

**Formats:** `.fnf` | `.m4a`

- Supports Fortnite Festival metadata and audio
- Lossless repackaging of supported M4A audio into Ogg Opus
- Native audio playback and seeking through BASSOPUS
- Instrument chart and karaoke visualizations
- Independent audio stem controls where available

> Please do not discuss where to obtain these files. They are supported — that's all that needs to be said.

---

### 🖥️ PC — Rocksmith / Rocksmith 2014

**Formats:** `.dat` | `.psarc`

Supports both the original Rocksmith and Rocksmith 2014.

- Native archive reading and selective asset extraction
- Native WEM audio playback through vgmstream and BASS
- Native album artwork conversion
- Pro Guitar (Lead and Rhythm) and Pro Bass visualizations
- Pitched vocals and karaoke lyrics
- Automatic intro and outro silence skipping

No external Rocksmith conversion toolkit is required.

---

### 🖥️ PC — Guitar Hero World Tour: Definitive Edition

**Formats:** `song.ini` | `.fsb.xen`

- Native FSB audio processing
- Full instrument chart and karaoke visualizations
- Multitrack audio playback
- Integrated chart conversion through GHWTDE2MIDI

---

### 🖥️ PC — Power Gig: Rise of the SixString

**Formats:** `.xml`

- Native multichannel XMA audio playback
- Independent audio stem controls
- Instrument chart and karaoke visualizations
- No intermediate WAV files or external XMA conversion tools required

---

### 🎮 Xbox 360 — BandFuse: Rock Legends

**Formats:** `LIVE`

- Native CLT audio playback using libopus and BASS
- Independent control of all six audio stems
- Pro Guitar (Lead and Rhythm) and Pro Bass visualizations
- Karaoke lyrics
- Native metadata parsing and album artwork conversion
- No intermediate WAV files or external BandFuse processing tools required

---

### 🎮 Xbox 360 — Rock Revolution

**Formats:** `.lua` with accompanying song assets

- Supports original Xbox 360 song files
- Expert Guitar and Bass chart visualizations
- Pro Drums visualization
- Automatic album artwork retrieval

Rock Revolution does not provide charted vocal lyrics.

> ⚠️ Rock Revolution audio preparation requires FFmpeg to be installed and available through the system PATH.

---

### 🖥️ PC — Guitar Praise

**Formats:** `.dpo` with accompanying song metadata

- Supports original PC song files
- Guitar and Bass chart visualizations
- Synchronized karaoke lyrics
- Native metadata and audio processing

---

### 🎤 UltraStar Deluxe

**Formats:** `.txt` with accompanying audio

- Native UltraStar Deluxe song support
- Pitched vocal visualization
- Multiple karaoke styles
- Up to three-part harmonies
- Support for combined audio or separate vocal and instrumental tracks
- Synchronized music video playback

---

### 🎤 Traditional Karaoke — MP3+G

**Formats:** `.cdg` | `.mp3` | `.zip`

Enjoy traditional karaoke directly in cPlayer!

- Supports paired MP3 and CDG files
- Supports ZIP archives containing a matching MP3/CDG pair
- Native CD+G graphics rendering
- Synchronized lyric highlighting and seeking
- Edge-preserving graphics upscaling for high-resolution displays
- Dynamic background color matching for widescreen displays
- Full-screen and second-screen playback
- Seamless song transitions and optional silence skipping

No additional karaoke software or external libraries are required.

---

## ⚡ Playback & Performance

Starting with v6.2.0, cPlayer features a completely redesigned song preparation and playback architecture.

While a song is playing, cPlayer automatically prepares the next song in the background. This works during both sequential and shuffled playback.

When the current song finishes, or you press Next, the upcoming song is already prepared and ready to play.

Optional automatic silence detection removes unnecessary silence at the beginning and end of songs, creating a much more continuous listening experience.

Manually selecting a song that has not been prepared may still require a short loading period.

---

## 💻 System Requirements

- Windows with support for .NET Framework 4.8.1
- Microsoft .NET Framework 4.8.1
- Microsoft Visual C++ Redistributable (x86)
- FFmpeg available through PATH for Rock Revolution support only

cPlayer is a 32-bit application and runs on compatible 64-bit Windows systems.

An internet connection is optional but required for automatic album artwork retrieval.

---

## 📖 Usability & Documentation

cPlayer is designed to be intuitive and easy to use.

Feel free to explore — most features are discoverable without guidance.

A built-in Help Hub provides documentation covering:

- Getting started
- Playback and audio controls
- Instrument chart visualizations
- Karaoke modes
- Second-screen and full-screen playback
- Troubleshooting

---

## 🛠️ Development Environment

- **Language:** C#
- **Framework:** .NET Framework 4.8.1
- **Architecture:** x86
- **IDE:** Visual Studio 2026

For best results, use the same environment.

See [BUILDING.md](BUILDING.md) for additional information.

---

## 🤝 Acknowledgements

cPlayer would not be possible without the contributions of numerous independent developers, reverse engineers, library authors and members of the rhythm gaming community.

A full list of acknowledgements is available within cPlayer.

Thank you to everyone who has helped this project grow over the years!

---

## 💬 Community & Support

If you have technical questions, want to report a bug or simply want to discuss cPlayer:

- You can find me in most Rock Band-related Discord servers under the username **Nemo**
- I also run my own Discord server, **Nemo's Nautilus**

Send me a message and let's talk.

---

## Final Notes

What started in 2014 as a simple Rock Band customs player has grown into something I never imagined it would become.

More than a decade later, it's still my pet project.

Enjoy.

**— Nemo**

*December 2026 · v6.2.0*
