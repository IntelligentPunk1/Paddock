using Paddock.Core.Localization;
using System.Windows;
using Paddock.App.Helpers;

namespace Paddock.App.Views;

/// <summary>
/// How Paddock is used, on one page: shown once to a new user, and from the
/// tray menu and Settings ("Quick Guide") whenever it is wanted again. Only
/// one is ever open.
/// </summary>
public partial class WelcomeWindow : Window
{
    private static WelcomeWindow? _open;

    private readonly App _app;

    private WelcomeWindow(bool firstRun)
    {
        InitializeComponent();
        WindowTheme.Follow(this);

        // On a small screen the guide scrolls rather than run off the bottom.
        MaxHeight = SystemParameters.WorkArea.Height - 24;

        _app = (App)Application.Current;
        var settings = _app.Settings.Settings;

        if (!firstRun)
        {
            Heading.Text = UiText.Get("QuickGuide");
            Subheading.Text = UiText.Get("EverythingPaddockDoesOnOnePage");
        }

        // Say what is true on this machine: the shortcut may be changed or off.
        var ways = new List<string>();
        if (settings.DoubleClickToHide)
            ways.Add(UiText.Get("DoubleClickAnEmptySpotOnThe"));
        if (_app.HotkeyActive)
            ways.Add(UiText.Format("Press0", settings.QuickHideHotkey));
        ways.Add(UiText.Get("UseTheTrayMenu"));

        var how = ways.Count == 1
            ? ways[0]
            : string.Join(", ", ways.Take(ways.Count - 1)) + UiText.Get("Or") + ways[^1];

        HideText.Text = char.ToUpperInvariant(how[0]) + how[1..]
            + UiText.Get("ToHideYourPaddocks")
            + (settings.QuickHideDesktopIcons ? UiText.Get("AndDesktopIcons") : "")
            + UiText.Get("DoItAgainToBringThemBack");

        TrayText.Text =
            UiText.Get("ItsIconInTheTaskbarSCorner")
            + UiText.Format("IconsInPaddocksAreOrdinaryFilesIn", _app.IconStore.StoreRoot)
            + UiText.Get("AndRestoreAllIconsToDesktopPuts");

        StartupSwitch.IsChecked = settings.StartWithWindows;

        Closed += (_, _) => _open = null;
    }

    /// <summary>Shows the guide, or brings the open one to the front.</summary>
    public static void ShowGuide(bool firstRun)
    {
        if (_open is { } existing)
        {
            existing.Activate();
            return;
        }

        _open = new WelcomeWindow(firstRun);
        _open.Show();
        _open.Activate();
    }

    private void Startup_Click(object sender, RoutedEventArgs e)
    {
        var enabled = StartupSwitch.IsChecked == true;

        _app.Settings.Settings.StartWithWindows = enabled;
        _app.Settings.Save();
        _app.StartupManager.SetStartupEnabled(enabled);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Draw_Click(object sender, RoutedEventArgs e)
    {
        Close();
        _app.Host?.CreatePaddockInteractive();
    }
}
