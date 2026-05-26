# PitchHud — a Melody Mania mod

Adds an on-screen pitch helper to the singing scene:

- **Target note name** (`A3`, `C4`, `F#5` …) printed on every note on the staff
- **Pitch you are actually singing** with semitone diff and cents deviation (`A4 ✓ +5¢`)
- **Per-note accuracy %** stamped on each note when it finishes (`75%`)
- Optional **rolling history strip** of recent beats as colored dots
- Five **color themes** (Default, High contrast, Pastel, Colorblind-safe, Neon)
- Six **position presets** for the sung-pitch overlay
- **Multiplayer** ready (per-player labels stacked vertically)
- **Apply settings** button rebuilds the HUD live without leaving the song
- Optional **hide-when-on-pitch** mode (sung label only shows when you're off)

Built on the mod API at <https://melodymania.org/learn/mods>; patterns derived
from [UltraStar Play](https://github.com/UltraStar-Deluxe/Play).

## Install

1. Subscribe is not yet available (no Steam Workshop entry — see [Releases](../../releases))
2. Download the latest `PitchHud-vX.Y.Z.zip` from Releases
3. In-game, press **F7**, run `mod.path`, note the folder
4. Unzip the contents into `<that folder>/PitchHud/`
5. Restart the game (or `mod.reload`), then enable PitchHud in *Settings → Mods*

## Layout

```
PitchHud/
├── modinfo.yml                  # Mod metadata
├── project.csproj               # IDE-only, points at the game's DLLs
├── 0-PitchHudModSettings.cs     # IModSettings — user-toggleable options
├── 1-PitchHudControl.cs         # MonoBehaviour — overlay + event subscription
├── 2-PitchHudSceneMod.cs        # ISceneMod — entry point for SingScene
├── recon.md                     # Pre-install verification steps
└── README.md
```

Scripts are loaded **alphabetically**, so the `0-`, `1-`, `2-` prefixes guarantee
settings type is defined before the control, and the control is defined before
the scene mod that instantiates it.

## Install

1. Launch Melody Mania, press **F7**, run `mod.path` — note the absolute path.
2. Copy this whole `PitchHud/` folder into that directory.
3. Restart the game (or run `mod.reload`).
4. Enable the mod in *Settings → Mods* if not enabled automatically.
5. Start a song. Look for the overlay at the top center.

## Develop

1. Run `recon.md` first (one-time, ~5 min). It verifies the type names match.
2. Open this folder in VS Code with the **C# Dev Kit** extension installed.
3. Edit `project.csproj` and replace `DEFAULT_DLL_FOLDER` with the path to
   `Melody Mania_Data/Managed/`. On Windows Steam this is typically:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\Melody Mania\Melody Mania_Data\Managed
   ```
4. Inside the game console: `mod.reload` after each `.cs` edit. Logs go to the
   console via `UnityEngine.Debug.Log`.

## Settings

| Setting | Default | Effect |
|---|---|---|
| Show target note | on | Hide if you just want a tuner-style display |
| Show sung note | on | The pitch you are actually producing |
| Show octave (A3 vs A) | on | Off = pitch class only |
| Show frequency (Hz) | off | Adds `(440.0 Hz)` after the sung note |

Settings live in `modsettings.json` next to the mod folder; they save/load
automatically.

## Publish to Steam Workshop

1. In-game *Workshop* menu → *Upload* → pick this folder.
2. Fill in title/description/preview image.
3. Submit. The workshop entry appears under your account.

(There is no separate Steam tool needed — Melody Mania ships its own uploader.)

## Known limitations

- Per-beat updates only (≈ tens of times per second), not raw audio frame rate.
  This is the same cadence the in-game pitch indicator uses.
- Multiplayer: currently subscribes to **all** `PlayerControls`; the last event
  wins on the shared label. A future version can render per-player labels.
- No layout customization yet (always top-center). Easy to extend in
  `BuildOverlay()`.

## Troubleshooting

- **Mod fails to load** → check `mod.interfaces` output (see `recon.md`). If
  `ISceneMod` is missing, the host build doesn't support this mod type.
- **Overlay shows `--` forever** → no mic input recognised. Check *Settings →
  Recording* and confirm a mic profile is active.
- **Compile errors after a game update** → run `recon.md` again; one of the
  type names probably changed.
