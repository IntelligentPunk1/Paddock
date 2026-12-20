using Paddock.Core.Localization;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;
using Paddock.Core.Models;
using Paddock.Core.Services;

namespace Paddock.App.ViewModels;

/// <summary>One entry in a drop-down: the value settings.json stores, and what the user reads.</summary>
public sealed record Choice(string Value, string Label)
{
    /// <summary>What a screen reader calls the entry.</summary>
    public override string ToString() => Label;
}

/// <summary>
/// The Settings window. Every change takes effect — and is saved — straight
/// away; there is no OK button to forget.
/// </summary>
public class SettingsViewModel : INotifyPropertyChanged
{
    private readonly App _app;
    private readonly SettingsService _service;

    /// <summary>A slider sends a value with every step; write the file once it settles.</summary>
    private readonly DispatcherTimer _saveSoon;

    private bool _isRecordingHotkey;

    public SettingsViewModel(App app)
    {
        _app = app;
        _service = app.Settings;

        _saveSoon = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        _saveSoon.Tick += (_, _) => SaveNow();

        var defaults = new PaddockModel
        {
            Style = Settings.CreatePaddockStyle(),
            TitleVisibility = Settings.DefaultPaddockTitleVisibility,
        };
        NewPaddockAppearance = new PaddockViewModel(defaults, app.PaddockManager, () =>
        {
            Settings.DefaultPaddockStyle = defaults.Style;
            Settings.DefaultPaddockTitleVisibility = defaults.TitleVisibility;
            SaveSoon();
        });
    }

    private AppSettings Settings => _service.Settings;

    public IReadOnlyList<Choice> Languages { get; } =
    [
        new("en", "English"),
        new("ru", "Русский"),
    ];

    public string Language
    {
        get => UiText.ResolveLanguage(Settings.Language);
        set
        {
            if (!UiText.IsSupported(value) || value == Settings.Language)
                return;

            Settings.Language = value;
            _service.Save();
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<Choice> Themes { get; } =
    [
        new("dark", UiText.Get("Dark")),
        new("light", UiText.Get("Light")),
        new("system", UiText.Get("MatchWindows")),
    ];

    public IReadOnlyList<Choice> RollUpModes { get; } =
    [
        new("click", UiText.Get("OnDoubleClick")),
        new("hover", UiText.Get("OnHover")),
    ];

    public string VersionText => $"Paddock {App.VersionText}";

    // --- General ---

    public bool StartWithWindows
    {
        get => Settings.StartWithWindows;
        set
        {
            Settings.StartWithWindows = value;
            SaveNow();
            _app.StartupManager.SetStartupEnabled(value);
            OnPropertyChanged();
        }
    }

    public string GlobalTheme
    {
        get => Themes.Any(t => t.Value == Settings.GlobalTheme) ? Settings.GlobalTheme : "dark";
        set
        {
            if (string.IsNullOrEmpty(value) || value == Settings.GlobalTheme)
                return;

            Settings.GlobalTheme = value;
            SaveNow();
            _app.ApplyTheme(value);
            OnPropertyChanged();
        }
    }

    // --- Showing and hiding ---

    public bool QuickHideEnabled
    {
        get => Settings.QuickHideEnabled;
        set
        {
            Settings.QuickHideEnabled = value;
            SaveNow();
            _app.ConfigureHotkey();
            OnPropertyChanged();
            HotkeyChanged();
        }
    }

    /// <summary>The shortcut as the button shows it — or the prompt, while a new one is being pressed.</summary>
    public string HotkeyText => _isRecordingHotkey ? UiText.Get("PressAShortcut") : Settings.QuickHideHotkey;

    public bool IsRecordingHotkey
    {
        get => _isRecordingHotkey;
        private set
        {
            _isRecordingHotkey = value;
            OnPropertyChanged();
            HotkeyChanged();
        }
    }

    /// <summary>Says so when the shortcut is wanted but another program has it.</summary>
    public string HotkeyDetail
    {
        get
        {
            if (_isRecordingHotkey)
                return UiText.Get("HoldCtrlAltOrWinAndPress");

            if (Settings.QuickHideEnabled && !_app.HotkeyActive)
                return UiText.Format("Text0IsInUseByAnotherProgram", Settings.QuickHideHotkey);

            return UiText.Get("HidesAndShowsYourPaddocksFromAny");
        }
    }

    public bool HotkeyHasProblem => !_isRecordingHotkey && Settings.QuickHideEnabled && !_app.HotkeyActive;

    /// <summary>
    /// The user clicked the shortcut to change it. The current one is let go
    /// meanwhile, so pressing it again can be recorded instead of acted on.
    /// </summary>
    public void BeginRecordingHotkey()
    {
        if (!Settings.QuickHideEnabled)
            return;

        Settings.QuickHideEnabled = false;
        _app.ConfigureHotkey();
        Settings.QuickHideEnabled = true;
        IsRecordingHotkey = true;
    }

    /// <summary>Ends recording: with a new shortcut, or (null) keeping the old one.</summary>
    public void EndRecordingHotkey(string? hotkey)
    {
        if (!_isRecordingHotkey)
            return;

        if (hotkey is not null)
        {
            Settings.QuickHideHotkey = hotkey;
            SaveNow();
        }

        _app.ConfigureHotkey();
        IsRecordingHotkey = false;
    }

    private void HotkeyChanged()
    {
        OnPropertyChanged(nameof(HotkeyText));
        OnPropertyChanged(nameof(HotkeyDetail));
        OnPropertyChanged(nameof(HotkeyHasProblem));
    }

    public bool DoubleClickToHide
    {
        get => Settings.DoubleClickToHide;
        set
        {
            Settings.DoubleClickToHide = value;
            SaveNow();
            _app.ConfigureDesktopGestures();
            OnPropertyChanged();
        }
    }

    public bool QuickHideDesktopIcons
    {
        get => Settings.QuickHideDesktopIcons;
        set { Settings.QuickHideDesktopIcons = value; SaveNow(); OnPropertyChanged(); }
    }

    // --- Arranging ---

    public bool DrawOnDesktop
    {
        get => Settings.DrawOnDesktop;
        set
        {
            Settings.DrawOnDesktop = value;
            SaveNow();
            _app.ConfigureDesktopGestures();
            OnPropertyChanged();
        }
    }

    public bool SnapEnabled
    {
        get => Settings.SnapEnabled;
        set { Settings.SnapEnabled = value; SaveNow(); OnPropertyChanged(); }
    }

    public double IntelligentSpacing
    {
        get => Settings.IntelligentSpacing;
        set { Settings.IntelligentSpacing = Math.Round(value); SaveSoon(); OnPropertyChanged(); }
    }

    public string RollUpExpandMode
    {
        get => RollUpModes.Any(m => m.Value == Settings.RollUpExpandMode) ? Settings.RollUpExpandMode : "click";
        set
        {
            if (string.IsNullOrEmpty(value))
                return;

            Settings.RollUpExpandMode = value;
            SaveNow();
            OnPropertyChanged();
        }
    }

    // --- New paddocks ---

    public PaddockViewModel NewPaddockAppearance { get; }

    /// <summary>Writes anything still waiting — call when the window closes.</summary>
    public void Flush()
    {
        if (_saveSoon.IsEnabled)
            SaveNow();
    }

    private void SaveSoon()
    {
        _saveSoon.Stop();
        _saveSoon.Start();
    }

    private void SaveNow()
    {
        _saveSoon.Stop();
        _service.Save();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
