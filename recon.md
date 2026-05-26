# Phase 1 — In-game reconnaissance

Before relying on the mod compiling cleanly, verify Melody Mania's commercial build
exposes the same types we use. Open the game console with **F7** and run these.

## 1. Locate the mods folder & list mod interfaces

```
mod.path
mod.interfaces
```

Expect to see at minimum:
- `ISceneMod`
- `IModSettings`
- `IOnLoadMod`

If `ISceneMod` is missing, this mod won't load — stop here and check with the
mod author on GitHub Discussions.

## 2. Verify the singing-scene types are reachable

Run each line in `mod.eval`. Each should return a non-null reference / type:

```csharp
typeof(EScene)
typeof(SceneEnteredContext)
typeof(SingSceneControl)
typeof(PlayerControl)
typeof(PlayerMicPitchTracker)
typeof(BeatAnalyzedEvent)
typeof(MidiUtils)
typeof(Note)
```

Anything that throws `TypeLoadException` is the blocker; tell us which one and we
adjust the code.

## 3. Verify the live event stream works

Start a song first, then in console:

```csharp
var sc = UnityEngine.Object.FindFirstObjectByType<SingSceneControl>();
sc.PlayerControls[0].PlayerMicPitchTracker.BeatAnalyzedEventStream
    .Subscribe(e => UnityEngine.Debug.Log(
        $"target={(e.NoteAtBeat != null ? e.NoteAtBeat.MidiNote : 0)} sung={e.RoundedRecordedMidiNote} freq={e.PitchEvent.Frequency}"))
```

Sing into the mic. You should see log lines stream out. If the names match but
nothing logs, `PlayerControls` may be empty (no mic configured) — set up a mic
profile first.

## 4. Verify name conversion

```csharp
MidiUtils.GetAbsoluteName(69)   // → "A4"
MidiUtils.GetAbsoluteName(60)   // → "C4"
MidiUtils.GetAbsoluteName(57)   // → "A3"
```

If all four pass, the mod will work as written. Move on to install.
