# Resident Evil Zero (GameCube / Wii) - format research

Research notes for [#1 - Add support for Resident Evil Zero GameCube and Wii platform](https://github.com/mehrqarox/Tool_Hazard/issues/1).
Goal: know what the game's data looks like and what already exists before writing code.

## Releases in scope

| Release | Platform | Notes |
|---|---|---|
| Resident Evil Zero / Biohazard 0 (2002) | GameCube, 2 discs | `GBZE08` (US), `GBZP08` (EU), `GBZJ08` (JP) |
| Resident Evil Archives: Resident Evil Zero (2008-2010) | Wii, 1 disc | `RBHE08` (US), `RBHP08` (EU) - a port of the GameCube game |
| Resident Evil 0 HD Remaster (2016) | PC / PS / Xbox / Switch | MT Framework - **out of scope**, completely different formats |

Disc images are standard GameCube/Wii images, so the file system can be extracted with
Dolphin, GCFT, Wiimms ISO Tools, etc. The useful data lives under a `bio0\` folder
(backgrounds are in `bio0\bg\`, for example).

Videos are `H4M` (Capcom/CRI), version 1.5 on GameCube according to the MultimediaWiki.

## Container: ARC archives (`.arc`)

RE0 packs most assets in `.arc` files. The format is a simple big-endian table
(32-byte header, 32-byte TOC entries). Documented by Nisto's `arcex`:
<https://github.com/Nisto/bio-tools/tree/master/bio0/arcex>

Header (32 bytes):

| Offset | Size | Meaning |
|---|---|---|
| 0x00 | 4 | unknown (not checked by arcex) |
| 0x04 | 4 | entry count (u32 big-endian) |
| 0x08 | 4 | TOC offset (u32 big-endian) |

TOC entry (32 bytes each):

| Offset | Size | Meaning |
|---|---|---|
| 0x00 | 4 | file offset (u32 big-endian) |
| 0x04 | 4 | file size (u32 big-endian) |
| 0x08 | 8 | file name (ASCII, not null-terminated when full) |
| 0x10 | 16 | file extension (ASCII, empty when the file has none) |

Entries are usually stored uncompressed, but payloads may themselves be
ALZ-compressed (see below). Older community tools (e.g. "St Vampyre" arcextract)
produce `.index` / `.dumm` files - that is just their naming of raw entries.

## Compression: ALZ / LZ (`.alz`, `.lz`)

Used for compressed files inside the archives. Fully documented by Nisto's
`alz-tool` (decompressor **and** compressor):
<https://github.com/Nisto/bio-tools/tree/master/bio0/alz-tool>

Header (5 bytes):

| Offset | Size | Meaning |
|---|---|---|
| 0x00 | 1 | type: 0 = stored, 1 = 10-bit offsets, 2 = variable-width offsets |
| 0x01 | 4 | decompressed size (u32 little-endian) |
| 0x05 | ... | bitstream |

The bitstream is read LSB-first from each byte. For every token:

* 1 control bit: `0` = literal, `1` = back-reference.
* Literal: the next 8 bits are the byte.
* Back-reference:
  * distance: 10 bits (type 1) or a variable-length value (type 2), then `+1`;
  * length: a variable-length value.

Variable-length values use a unary prefix followed by a value: read zero bits until
a `1` bit, the number `i` of zeros selects the value width from `{2, 4, 6, 10}`
bits, then read that many bits. The dictionary window is at most 1024 bytes.

Type 0 is just the payload stored after the 5-byte header.

## Backgrounds: MHP (`.mhp`)

Room backgrounds are `*.mhp` files in `bio0\bg\`. They are a JPEG-like compressed
image format; existing tools convert them to JPG:

* PacoChan, RE GC Background Extractor (also handles REmake `.bgz`):
  <https://pacochan.net/software/re-gc-bg-extractor>
* MarkGrass, "Bio Zero MHP - JPG Converter" (Romhacking.net utility 1133).

Some images are encoded in a variant that even those tools cannot fix, so the exact
MHP layout is not fully documented publicly.

## Text

Text uses a custom code page: `0x00` terminates a string, `0x01` is a newline, and
other low values are control codes (color, option prompt, continuation...).
Mapping tables and a converter live in Nisto's `text-extract`:
<https://github.com/Nisto/bio-tools/tree/master/bio0/text-extract>
The tables differ between the trial edition and the retail Japanese/US releases,
and some areas appear to swap code points, so a complete editor still needs work.

Message data (`bio0\message\message.arc`) and location tables
(`bio0\scene\loctbl.arc`) are stored as `.lz` entries with a header
`02 <u32 decompressed size>` - the ALZ header - and an ALZ bitstream with one
difference: the control bit is inverted (0 = back-reference, 1 = literal).
Verified against all 30 `.lz` files of the trial edition (exact declared size,
at most 7 padding bits); `AlzCodec` now accepts both conventions.

## Verified against the trial edition (2026)

Data: Biohazard Zero Trial Edition (Japan), NKit/GCZ image. Extracted with a GCM
FST reader; 2720 files in `bio0\` and `view\`.

* Disc contents: `.tpl` textures (836), sound banks (`.sam .sdi .poo .pro .son`),
  `.eff`/`.efs` effects, 5 `.arc` archives, 6 `.mhp`, 3 `.h4m` movies.
* The ARC layout in this document was verified on all 6 archives
  (220, 2, 12, 18, 173 and 17 entries). Extract + repack round-trips exactly.
* `.bin`/`.tbl` model banks (e.g. `bio0\bg\bt.bin` + `bt.tbl`) are ARC archives
  themselves and contain nested `.arc` entries (`btc00.arc`, ...).
* MHP files start with the magic `MTHP` (not a bare JPEG): a 32-byte header
  (total size, several offset/size fields), followed by a chain of 32-byte
  `THP ` frame descriptors from 0x20. In each descriptor, field 4 (0x10) is the
  JPEG offset and field 6 (0x18) the aligned end of that frame's data; the
  JPEGs follow the descriptor table (first one at 0x7a0 in the large files).
  Frames are baseline JPEGs (Adobe Photoshop COM marker, DQT/SOF0/DHT/SOS) but
  most streams contain extraneous bytes or truncated data segments that
  decoders such as libjpeg/GDI+ tolerate and still render.
  `Extract MHP Background Images` walks the descriptor chain, trims each frame
  at its last EOI marker and writes `frame_NNN.jpg`.
  Small files (e.g. `trc16040.mhp`) are single-image variants with one
  descriptor.
* The only `.alz` file on disc (`bio0\texture\sub.alz`) is actually an ARC archive
  (17 entries), but 30 genuine ALZ streams were confirmed as `.lz` entries
  (message data and location tables) - see the compression note above.

## Models and other data

* Models live inside `.arc` files and are compressed (the RE4 GC/Wii stage-model
  comparison comes up repeatedly in the RE Modding forums).
  <https://residentevilmodding.boards.net/thread/2701/open-resident-evil-extract-models>
* No public model extractor existed as of that thread; a few models were ripped
  with 3D capture tools and are on The Models Resource.
* The trial edition stores some models as `.bin` with `TPL` textures.
* RE1 (GameCube) uses the same engine family; JADERLINK's `RE1_GC_TOOLS`
  (extraction of DAT/EMD/EMG/BIN) is a useful structural reference:
  <https://github.com/JADERLINK/RE1_GC_TOOLS>
* The HD remaster randomizer (<https://github.com/HansRandomizer/Resident-Evil-0-Randomizer>)
  works on the MT Framework version only and is not applicable here.

## Implementation plan for Tool Hazard 1.1

Phase 1 - implemented in 1.1 (`Biohazard/RE0/`):
- [x] ALZ decompressor/compressor (types 0/1/2), round-trip tested.
- [x] ARC extractor/repacker, round-trip tested.
- [x] "RE0 (GC/Wii)" menu section.

Phase 2 - needs sample files from a retail disc to verify:
4. [x] MHP background export (JPG plus a decoded PNG copy) - implemented against the trial edition.
5. Text extraction with per-region code point tables.

Phase 3 - research still needed:
6. Model viewing: extract an ARC, ALZ-decompress entries, then identify the model headers.

To move past Phase 1 we need legally-owned game files (a GameCube ISO or extracted
`bio0` folder). The ARC and ALZ formats above can be implemented and unit-tested
against synthetic data immediately.
