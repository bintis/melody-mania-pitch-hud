using System;
using System.Collections.Generic;
using UniInject;
using UniRx;
using UnityEngine;
using UnityEngine.UIElements;

public class PitchHudControl : MonoBehaviour, INeedInjection, IInjectionFinishedListener
{
    [Inject] private SingSceneControl singSceneControl;
    [Inject] private UIDocument uiDocument;
    [Inject] private PitchHudModSettings modSettings;

    private readonly List<IDisposable> subscriptions = new List<IDisposable>();
    private readonly List<PlayerHud> playerHuds = new List<PlayerHud>();
    private VisualElement playerHudsRoot;

    private Color colorPerfect, colorClose, colorOff, colorWrong, colorIdle;

    private class PlayerHud
    {
        public PlayerControl Player;
        public int PlayerIndex;
        public int PlayerCount;

        public VisualElement SungContainer;
        public Label PrefixLabel;
        public Label SungLabel;
        public Label DiffLabel;
        public Label CentsLabel;

        public VisualElement HistoryStrip;
        public Queue<VisualElement> HistoryItems = new Queue<VisualElement>();

        public Note CurrentNote;
        public int HitBeats;
        public int TotalBeats;
        public Dictionary<Note, Label> NoteAccuracyLabels = new Dictionary<Note, Label>();
    }

    public void OnInjectionFinished()
    {
        ApplyTheme(modSettings.ColorTheme);
        BuildEverything();
        SubscribeToPlayers();

        PitchHudModSettings.ApplyRequested += OnApplyRequested;
    }

    private void OnApplyRequested()
    {
        ApplyTheme(modSettings.ColorTheme);
        TearDownOverlay();
        DisposeSubscriptions();
        BuildEverything();
        SubscribeToPlayers();
    }

    private void TearDownOverlay()
    {
        if (playerHudsRoot != null && playerHudsRoot.parent != null)
            playerHudsRoot.parent.Remove(playerHudsRoot);
        playerHudsRoot = null;
        playerHuds.Clear();
    }

    private void DisposeSubscriptions()
    {
        foreach (IDisposable s in subscriptions) s.Dispose();
        subscriptions.Clear();
    }

    // ============= THEME =============

    private void ApplyTheme(EPitchHudTheme theme)
    {
        switch (theme)
        {
            case EPitchHudTheme.HighContrast:
                colorPerfect = ParseHex("#FFFFFF"); colorClose = ParseHex("#FFE600");
                colorOff = ParseHex("#FF8C00");     colorWrong = ParseHex("#FF1F1F");
                colorIdle = ParseHex("#BBBBBB"); break;
            case EPitchHudTheme.Pastel:
                colorPerfect = ParseHex("#A8FFB8"); colorClose = ParseHex("#FFEDA8");
                colorOff = ParseHex("#FFC4A8");     colorWrong = ParseHex("#FFA8B5");
                colorIdle = ParseHex("#C5BAFF"); break;
            case EPitchHudTheme.Colorblind:
                colorPerfect = ParseHex("#3EA1FF"); colorClose = ParseHex("#FFE933");
                colorOff = ParseHex("#FF8E33");     colorWrong = ParseHex("#E91E1E");
                colorIdle = ParseHex("#BBBBBB"); break;
            case EPitchHudTheme.Neon:
                colorPerfect = ParseHex("#39FF14"); colorClose = ParseHex("#FFFF00");
                colorOff = ParseHex("#FF8800");     colorWrong = ParseHex("#FF00AA");
                colorIdle = ParseHex("#00E5FF"); break;
            default:
                colorPerfect = ParseHex("#3FFF7B"); colorClose = ParseHex("#FFE933");
                colorOff = ParseHex("#FF8E33");     colorWrong = ParseHex("#FF3D5E");
                colorIdle = ParseHex("#A8DCFF"); break;
        }
    }

    private static Color ParseHex(string hex)
    {
        Color c;
        if (ColorUtility.TryParseHtmlString(hex, out c)) return c;
        return Color.white;
    }

    // ============= BUILD =============

    private void BuildEverything()
    {
        if (!modSettings.ShowSungNote && !modSettings.ShowHistoryStrip) return;

        VisualElement root = uiDocument.rootVisualElement;
        playerHudsRoot = new VisualElement();
        playerHudsRoot.name = "pitchHudRoot";
        playerHudsRoot.pickingMode = PickingMode.Ignore;
        playerHudsRoot.style.position = Position.Absolute;
        playerHudsRoot.style.left = 0f;
        playerHudsRoot.style.right = 0f;
        playerHudsRoot.style.top = 0f;
        playerHudsRoot.style.bottom = 0f;
        root.Add(playerHudsRoot);

        var players = singSceneControl.PlayerControls;
        int n = 0;
        foreach (PlayerControl pc in players) n++;
        int i = 0;
        foreach (PlayerControl pc in players)
        {
            PlayerHud hud = new PlayerHud();
            hud.Player = pc;
            hud.PlayerIndex = i;
            hud.PlayerCount = n;
            BuildPlayerHud(hud);
            playerHuds.Add(hud);
            i++;
        }
    }

    private void BuildPlayerHud(PlayerHud hud)
    {
        int rowOffset = hud.PlayerIndex * (modSettings.SungLabelFontSize + 30);

        if (modSettings.ShowSungNote)
        {
            hud.SungContainer = new VisualElement();
            hud.SungContainer.name = "pitchHudSung_" + hud.PlayerIndex;
            hud.SungContainer.pickingMode = PickingMode.Ignore;
            hud.SungContainer.style.position = Position.Absolute;
            hud.SungContainer.style.left = 0f;
            hud.SungContainer.style.right = 0f;
            hud.SungContainer.style.flexDirection = FlexDirection.Row;
            hud.SungContainer.style.alignItems = Align.Center;

            ApplyPosition(hud.SungContainer, modSettings.SungLabelPosition,
                          (float)modSettings.SungLabelOffsetPx + rowOffset);

            if (hud.PlayerCount > 1)
            {
                hud.PrefixLabel = MakeLabel("P" + (hud.PlayerIndex + 1) + ":",
                    Mathf.Max(14, modSettings.SungLabelFontSize / 2));
                hud.PrefixLabel.style.color = colorIdle;
                hud.SungContainer.Add(hud.PrefixLabel);
            }

            hud.SungLabel  = MakeLabel("--", modSettings.SungLabelFontSize);
            hud.DiffLabel  = MakeLabel("",   Mathf.Max(14, modSettings.SungLabelFontSize / 2));
            hud.CentsLabel = MakeLabel("",   Mathf.Max(12, modSettings.SungLabelFontSize / 3));

            hud.SungContainer.Add(hud.SungLabel);
            hud.SungContainer.Add(hud.DiffLabel);
            if (modSettings.ShowCents) hud.SungContainer.Add(hud.CentsLabel);

            playerHudsRoot.Add(hud.SungContainer);
        }

        if (modSettings.ShowHistoryStrip)
        {
            hud.HistoryStrip = new VisualElement();
            hud.HistoryStrip.name = "pitchHudHistory_" + hud.PlayerIndex;
            hud.HistoryStrip.pickingMode = PickingMode.Ignore;
            hud.HistoryStrip.style.position = Position.Absolute;
            hud.HistoryStrip.style.bottom = 30f + hud.PlayerIndex * 24f;
            hud.HistoryStrip.style.left = 0f;
            hud.HistoryStrip.style.right = 0f;
            hud.HistoryStrip.style.height = 16f;
            hud.HistoryStrip.style.flexDirection = FlexDirection.Row;
            hud.HistoryStrip.style.justifyContent = Justify.Center;
            hud.HistoryStrip.style.alignItems = Align.Center;
            playerHudsRoot.Add(hud.HistoryStrip);
        }
    }

    private static void ApplyPosition(VisualElement c, EPitchHudPosition pos, float offset)
    {
        bool isTop = pos == EPitchHudPosition.TopLeft
                  || pos == EPitchHudPosition.TopCenter
                  || pos == EPitchHudPosition.TopRight;
        if (isTop) c.style.top = offset; else c.style.bottom = offset;

        bool isLeft  = pos == EPitchHudPosition.TopLeft  || pos == EPitchHudPosition.BottomLeft;
        bool isRight = pos == EPitchHudPosition.TopRight || pos == EPitchHudPosition.BottomRight;
        c.style.justifyContent = isLeft ? Justify.FlexStart
                              : isRight ? Justify.FlexEnd
                              : Justify.Center;
        if (isLeft)  c.style.paddingLeft  = 24f;
        if (isRight) c.style.paddingRight = 24f;
    }

    private Label MakeLabel(string text, int fontSize)
    {
        Label l = new Label(text);
        l.style.fontSize = (float)fontSize;
        l.style.color = colorIdle;
        l.style.marginLeft = 8f;
        l.style.marginRight = 8f;
        l.style.unityTextOutlineColor = new Color(0f, 0f, 0f, 0.9f);
        l.style.unityTextOutlineWidth = 1.4f;
        return l;
    }

    // ============= SUBSCRIBE =============

    private void SubscribeToPlayers()
    {
        foreach (PlayerHud hud in playerHuds)
        {
            PlayerHud capture = hud;
            IDisposable beatSub = capture.Player.PlayerMicPitchTracker.BeatAnalyzedEventStream
                .Subscribe(evt => OnBeatAnalyzed(capture, evt));
            subscriptions.Add(beatSub);

            if (modSettings.ShowTargetNote || modSettings.ShowNoteAccuracy)
            {
                IDisposable targetSub = capture.Player.PlayerUiControl.NoteDisplayer.TargetNoteControlCreatedEventStream
                    .Subscribe(evt => OnTargetNoteControlCreated(capture, evt));
                subscriptions.Add(targetSub);
            }
        }
    }

    // ============= TARGET NOTE LABEL + ACCURACY ANCHOR =============

    private void OnTargetNoteControlCreated(PlayerHud hud, TargetNoteControlCreatedEvent evt)
    {
        TargetNoteControl tnc = evt.TargetNoteControl;
        if (tnc == null || tnc.Note == null || tnc.VisualElement == null) return;

        VisualElement holder = new VisualElement();
        holder.pickingMode = PickingMode.Ignore;
        holder.style.position = Position.Absolute;
        holder.style.top = 0f;
        holder.style.bottom = 0f;
        holder.style.left = 0f;
        holder.style.right = 0f;
        holder.style.flexDirection = FlexDirection.Row;
        holder.style.justifyContent = Justify.Center;
        holder.style.alignItems = Align.Center;

        if (modSettings.ShowTargetNote)
        {
            Label noteName = new Label(NoteName(tnc.Note.MidiNote));
            noteName.pickingMode = PickingMode.Ignore;
            noteName.style.fontSize = (float)modSettings.NoteLabelFontSize;
            noteName.style.color = new Color(1f, 1f, 1f, 0.95f);
            noteName.style.unityTextOutlineColor = new Color(0f, 0f, 0f, 0.9f);
            noteName.style.unityTextOutlineWidth = 1.2f;
            holder.Add(noteName);
        }

        if (modSettings.ShowNoteAccuracy)
        {
            Label accuracyLabel = new Label("");
            accuracyLabel.pickingMode = PickingMode.Ignore;
            accuracyLabel.style.fontSize = Mathf.Max(10f, modSettings.NoteLabelFontSize * 0.85f);
            accuracyLabel.style.marginLeft = 4f;
            accuracyLabel.style.color = colorIdle;
            accuracyLabel.style.unityTextOutlineColor = new Color(0f, 0f, 0f, 0.9f);
            accuracyLabel.style.unityTextOutlineWidth = 1f;
            holder.Add(accuracyLabel);
            hud.NoteAccuracyLabels[tnc.Note] = accuracyLabel;
        }

        tnc.VisualElement.Add(holder);
    }

    // ============= BEAT TICK =============

    private void OnBeatAnalyzed(PlayerHud hud, BeatAnalyzedEvent evt)
    {
        int targetMidi = evt.NoteAtBeat != null ? evt.NoteAtBeat.MidiNote : 0;
        int sungMidi   = evt.RoundedRecordedMidiNote;
        float freq     = evt.PitchEvent != null ? evt.PitchEvent.Frequency : 0f;

        // ---- per-note accuracy tracking ----
        if (modSettings.ShowNoteAccuracy)
        {
            if (!ReferenceEquals(evt.NoteAtBeat, hud.CurrentNote))
            {
                FinalizeNoteAccuracy(hud);
                hud.CurrentNote = evt.NoteAtBeat;
                hud.HitBeats = 0;
                hud.TotalBeats = 0;
            }
            if (hud.CurrentNote != null && sungMidi > 0)
            {
                hud.TotalBeats++;
                if (Mathf.Abs(hud.CurrentNote.MidiNote - sungMidi) <= 1) hud.HitBeats++;
            }
        }

        // ---- sung label ----
        if (hud.SungContainer != null)
        {
            hud.SungLabel.text = FormatNote(sungMidi, modSettings.ShowFrequencyHz, freq);
            UpdateColorAndDiff(hud, targetMidi, sungMidi, freq);
        }

        // ---- history strip ----
        if (modSettings.ShowHistoryStrip && hud.HistoryStrip != null)
        {
            PushHistory(hud, targetMidi, sungMidi);
        }
    }

    private void UpdateColorAndDiff(PlayerHud hud, int targetMidi, int sungMidi, float sungFreq)
    {
        if (targetMidi <= 0 || sungMidi <= 0)
        {
            hud.SungContainer.style.visibility = Visibility.Visible;
            hud.SungLabel.style.color = colorIdle;
            hud.DiffLabel.text = "";
            hud.CentsLabel.text = "";
            return;
        }

        int semitones = Mathf.Abs(targetMidi - sungMidi);
        bool onPitch = semitones == 0;

        if (modSettings.HideWhenOnPitch && onPitch)
        {
            hud.SungContainer.style.visibility = Visibility.Hidden;
            return;
        }
        hud.SungContainer.style.visibility = Visibility.Visible;

        Color c = onPitch ? colorPerfect
                : semitones <= 2 ? colorClose
                : semitones <= 5 ? colorOff
                : colorWrong;
        hud.SungLabel.style.color = c;

        int signed = sungMidi - targetMidi;
        if (signed == 0)
            hud.DiffLabel.text = "✓";
        else if (Mathf.Abs(signed) > 11)
            hud.DiffLabel.text = "✗";
        else
            hud.DiffLabel.text = signed > 0 ? "+" + signed : signed.ToString();
        hud.DiffLabel.style.color = c;

        if (modSettings.ShowCents && sungFreq > 0f)
        {
            float targetFreq = MidiUtils.CalculateFrequency(targetMidi);
            if (targetFreq > 0f)
            {
                float cents = Mathf.Log(sungFreq / targetFreq, 2f) * 1200f;
                cents = Mathf.Clamp(cents, -100f, 100f);
                int cInt = Mathf.RoundToInt(cents);
                hud.CentsLabel.text = (cInt > 0 ? "+" + cInt : cInt.ToString()) + "¢";
                hud.CentsLabel.style.color = c;
            }
        }
        else
        {
            hud.CentsLabel.text = "";
        }
    }

    // ============= HISTORY STRIP =============

    private void PushHistory(PlayerHud hud, int targetMidi, int sungMidi)
    {
        VisualElement dot = new VisualElement();
        dot.pickingMode = PickingMode.Ignore;
        dot.style.width = 10f;
        dot.style.height = 10f;
        dot.style.marginLeft = 2f;
        dot.style.marginRight = 2f;
        dot.style.borderTopLeftRadius = 5f;
        dot.style.borderTopRightRadius = 5f;
        dot.style.borderBottomLeftRadius = 5f;
        dot.style.borderBottomRightRadius = 5f;

        Color c = colorIdle;
        if (targetMidi > 0 && sungMidi > 0)
        {
            int s = Mathf.Abs(targetMidi - sungMidi);
            c = s == 0 ? colorPerfect
              : s <= 2 ? colorClose
              : s <= 5 ? colorOff
              : colorWrong;
        }
        dot.style.backgroundColor = c;
        hud.HistoryStrip.Add(dot);
        hud.HistoryItems.Enqueue(dot);

        while (hud.HistoryItems.Count > modSettings.HistoryStripLength)
        {
            VisualElement old = hud.HistoryItems.Dequeue();
            hud.HistoryStrip.Remove(old);
        }
    }

    // ============= PER-NOTE ACCURACY =============

    private void FinalizeNoteAccuracy(PlayerHud hud)
    {
        if (hud.CurrentNote == null || hud.TotalBeats <= 0) return;
        int pct = (hud.HitBeats * 100) / hud.TotalBeats;

        Label label;
        if (hud.NoteAccuracyLabels.TryGetValue(hud.CurrentNote, out label) && label != null)
        {
            label.text = pct + "%";
            label.style.color = pct >= 80 ? colorPerfect
                              : pct >= 50 ? colorClose
                              : pct >= 20 ? colorOff
                              : colorWrong;
        }
    }

    // ============= UTILITY =============

    private string NoteName(int midi)
    {
        return modSettings.ShowOctave ? MidiUtils.GetAbsoluteName(midi) : MidiUtils.GetRelativeName(midi);
    }

    private string FormatNote(int midi, bool withFreq, float freq)
    {
        if (midi <= 0) return "--";
        string name = NoteName(midi);
        return withFreq && freq > 0f ? string.Format("{0} ({1:0.0} Hz)", name, freq) : name;
    }

    private void OnDestroy()
    {
        PitchHudModSettings.ApplyRequested -= OnApplyRequested;
        DisposeSubscriptions();
    }
}
