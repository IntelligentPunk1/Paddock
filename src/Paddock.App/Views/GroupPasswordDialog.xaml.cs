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

    private int _inputRevision;
    private Task<bool>? _unlockCheck;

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
        if (action == PasswordAction.Unlock)
            CurrentSecret.PasswordChanged += UnlockInputChanged;
        Loaded += (_, _) =>
        {
            Activate();
            (_previous == null ? NewSecret : CurrentSecret).Focus();
        };
        Closed += (_, _) =>
        {
            CurrentSecret.PasswordChanged -= UnlockInputChanged;
            _inputRevision++;
            _unlockCheck = null;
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

    private async void UnlockInputChanged(object sender, RoutedEventArgs e)
    {
        var revision = ++_inputRevision;
        _unlockCheck = null;
        Problem.Text = "";
        int length;
        using (var input = CurrentSecret.SecurePassword)
            length = input.Length;
        if (length < 4) return;

        // Skip the typing pause only at the verified PIN length. Always check the full hash.
        if (_group.KnownPinLength is int expected)
        {
            if (length != expected) return;
        }
        else
        {
            await Task.Delay(180);
        }
        if (revision == _inputRevision && IsVisible && Fields.IsEnabled)
            await TryUnlockAsync(automatic: true);
    }

    private async Task TryUnlockAsync(bool automatic)
    {
        if (_previous == null) return;
        if (!automatic) Fields.IsEnabled = Confirm.IsEnabled = false;

        // Enter can reuse the pending check for this exact input.
        if (_unlockCheck == null)
        {
            var current = CurrentSecret.Password;
            _unlockCheck = Task.Run(() => _previous.Matches(current));
        }
        var check = _unlockCheck;
        var valid = await check;
        if (check != _unlockCheck || !IsVisible || _previous != _group.Protection) return;
        if (automatic && !Fields.IsEnabled) return;
        if (valid)
        {
            using var input = CurrentSecret.SecurePassword;
            _group.UnlockVerified(input.Length);
            DialogResult = true;
        }
        else if (!automatic)
        {
            CurrentSecret.Clear();
            Error("GroupWrong", CurrentSecret);
        }
    }

    private async void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Confirm.IsEnabled) return;
        if (_action == PasswordAction.Unlock)
        {
            await TryUnlockAsync(automatic: false);
            return;
        }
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
        if (!_group.UpdateProtection(updated))
        {
            Error("GroupSaveError", _previous == null ? NewSecret : CurrentSecret);
            return;
        }
        DialogResult = true;
    }
}
