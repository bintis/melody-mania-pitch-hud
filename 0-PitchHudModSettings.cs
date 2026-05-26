using System.Collections.Generic;

public enum EPitchHudTheme
{
    Default,
    HighContrast,
    Pastel,
    Colorblind,
    Neon,
}

public enum EPitchHudPosition
{
    BottomCenter,
    BottomLeft,
    BottomRight,
    TopCenter,
    TopLeft,
    TopRight,
}

public class PitchHudModSettings : IModSettings
{
    // ---- display toggles ----
    public bool ShowTargetNote { get; set; } = true;
    public bool ShowSungNote { get; set; } = true;
    public bool ShowOctave { get; set; } = true;
    public bool ShowFrequencyHz { get; set; } = false;
    public bool ShowCents { get; set; } = true;
    public bool ShowNoteAccuracy { get; set; } = true;
    public bool ShowHistoryStrip { get; set; } = false;
    public bool HideWhenOnPitch { get; set; } = false;

    // ---- look & feel ----
    public EPitchHudTheme ColorTheme { get; set; } = EPitchHudTheme.Default;
    public EPitchHudPosition SungLabelPosition { get; set; } = EPitchHudPosition.BottomCenter;
    public int NoteLabelFontSize { get; set; } = 12;
    public int SungLabelFontSize { get; set; } = 40;
    public int SungLabelOffsetPx { get; set; } = 110;
    public int HistoryStripLength { get; set; } = 24;

    public List<IModSettingControl> GetModSettingControls()
    {
        return new List<IModSettingControl>()
        {
            new BoolModSettingControl(() => ShowTargetNote, v => ShowTargetNote = v) { Label = "Show target note on each note" },
            new BoolModSettingControl(() => ShowNoteAccuracy, v => ShowNoteAccuracy = v) { Label = "Show per-note accuracy %" },
            new BoolModSettingControl(() => ShowSungNote, v => ShowSungNote = v) { Label = "Show sung-pitch overlay" },
            new BoolModSettingControl(() => ShowOctave, v => ShowOctave = v) { Label = "Show octave (A3 vs A)" },
            new BoolModSettingControl(() => ShowFrequencyHz, v => ShowFrequencyHz = v) { Label = "Show frequency (Hz)" },
            new BoolModSettingControl(() => ShowCents, v => ShowCents = v) { Label = "Show cents deviation (±N¢)" },
            new BoolModSettingControl(() => ShowHistoryStrip, v => ShowHistoryStrip = v) { Label = "Show history strip (last N beats)" },
            new BoolModSettingControl(() => HideWhenOnPitch, v => HideWhenOnPitch = v) { Label = "Hide sung label when on pitch" },
            new EnumModSettingControl<EPitchHudTheme>(() => ColorTheme, v => ColorTheme = v) { Label = "Color theme" },
            new EnumModSettingControl<EPitchHudPosition>(() => SungLabelPosition, v => SungLabelPosition = v) { Label = "Sung label position" },
            new IntModSettingControl(() => NoteLabelFontSize, v => NoteLabelFontSize = v) { Label = "Note label font size" },
            new IntModSettingControl(() => SungLabelFontSize, v => SungLabelFontSize = v) { Label = "Sung label font size" },
            new IntModSettingControl(() => SungLabelOffsetPx, v => SungLabelOffsetPx = v) { Label = "Sung label distance from edge (px)" },
            new IntModSettingControl(() => HistoryStripLength, v => HistoryStripLength = v) { Label = "History strip length (beats)" },
            new ButtonModSettingControl("Apply settings (rebuild HUD)", _ => PitchHudModSettings.RequestApply()) { },
        };
    }

    public static System.Action ApplyRequested;
    public static void RequestApply() { if (ApplyRequested != null) ApplyRequested(); }
}
