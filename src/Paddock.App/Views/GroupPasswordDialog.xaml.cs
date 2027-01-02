using System.Windows;
using System.Windows.Controls;
using Paddock.App.Helpers;
using Paddock.App.ViewModels;
using Paddock.Core.Localization;
using Paddock.Core.Models;

namespace Paddock.App.Views;

internal enum PasswordAction { Set, Change, Remove, Unlock }

public partial class GroupPasswordDialog : Window
{
    private readonly PaddockViewModel _group;
    private readonly PasswordAction _action;
    private readonly GroupCredential? _previous;

    internal GroupPasswordDialog(PaddockViewModel group, PasswordAction action)
    {
        InitializeComponent();
        WindowTheme.Follow(this);
        _group = group;
        _action = action;
        _previous = group.Protection;
        Title = UiText.Get("Group" + action);
        GroupTitle.Text = group.Title;
        CurrentLabel.Text = UiText.Get(_previous?.IsPin == true ? "GroupCurrentPin" : "GroupCurrentPassword");
        PinMode.IsChecked = _previous?.IsPin == true;
        if (_previous == null) CurrentPanel.Visibility = Visibility.Collapsed;
        if (action is PasswordAction.Remove or PasswordAction.Unlock)
            NewPanel.Visibility = Visibility.Collapsed;
        Loaded += (_, _) =>
        {
            Activate();
            (_previous == null ? NewSecret : CurrentSecret).Focus();
        };
        Closed += (_, _) =>
        {
            CurrentSecret.Clear();
            NewSecret.Clear();
            Repeated.Clear();
        };
    }

    private void Error(string key, PasswordBox field)
    {
        Fields.IsEnabled = Confirm.IsEnabled = true;
        Problem.Text = UiText.Get(key);
        field.Focus();
        field.SelectAll();
    }

    private async void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Confirm.IsEnabled) return;
        var setting = _action is PasswordAction.Set or PasswordAction.Change;
        var pin = PinMode.IsChecked == true;
        var secret = NewSecret.Password;
        if (setting && !GroupCredential.Valid(secret, pin))
        {
            Error(pin ? "GroupInvalidPin" : "GroupInvalidPassword", NewSecret);
            return;
        }
        if (setting && secret != Repeated.Password)
        {
            Error("GroupMismatch", Repeated);
            return;
        }

        Fields.IsEnabled = Confirm.IsEnabled = false;
        var current = CurrentSecret.Password;
        var valid = _previous == null ? _action == PasswordAction.Set
            : await Task.Run(() => _previous.Matches(current));
        if (!IsVisible) return;
        if (!valid)
        {
            CurrentSecret.Clear();
            Error("GroupWrong", CurrentSecret);
            return;
        }

        var updated = setting ? await Task.Run(() => GroupCredential.Create(secret, pin)) : null;
        // A session lock or Cancel may have closed the dialog during verification.
        if (!IsVisible || _previous != _group.Protection) return;
        if (_action == PasswordAction.Unlock)
            _group.UnlockVerified();
        else if (!_group.UpdateProtection(updated))
        {
            Error("GroupSaveError", _previous == null ? NewSecret : CurrentSecret);
            return;
        }
        DialogResult = true;
    }
}
