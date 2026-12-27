using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Tailgrab.PlayerManagement;

namespace Tailgrab.Studio
{
    public partial class StudioWindow : Window
    {
        private readonly ObservableCollection<Player> _active = [];
        private readonly ObservableCollection<Player> _past = [];

        public event EventHandler<PlayerSelectedEventArgs>? PlayerSelected;

        public StudioWindow()
        {
#pragma warning disable WPF0001 // Fluent ThemeMode is still marked experimental
            ThemeMode = ThemeMode.System;
#pragma warning restore WPF0001
            InitializeComponent();
            PlayerManager.PlayerChanged += OnPlayerChanged;
            foreach (var player in PlayerManager.GetAllPlayers().ToList()) _active.Add(player);
            Show(_active);
            Closed += (_, _) => PlayerManager.PlayerChanged -= OnPlayerChanged;
        }

        // Raised on background threads, so hop to the UI thread.
        private void OnPlayerChanged(object? sender, PlayerChangedEventArgs e) => Dispatcher.BeginInvoke(() =>
        {
            var player = e.Player;
            switch (e.Type)
            {
                case PlayerChangedEventArgs.ChangeType.Added:
                    if (!_active.Contains(player)) _active.Add(player);
                    break;
                case PlayerChangedEventArgs.ChangeType.Removed:
                    if (_active.Remove(player)) _past.Insert(0, player);
                    break;
                case PlayerChangedEventArgs.ChangeType.Cleared:
                    foreach (var p in _active) _past.Insert(0, p);
                    _active.Clear();
                    break;
                default:
                    Players?.Items.Refresh();
                    break;
            }
        });

        private void Show(ObservableCollection<Player> source)
        {
            Players.ItemsSource = source;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string text = Filter.Text.Trim();
            CollectionViewSource.GetDefaultView(Players.ItemsSource).Filter = item =>
                item is Player p && (p.DisplayName.Contains(text, StringComparison.OrdinalIgnoreCase)
                                     || p.AvatarName.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        private void OnNavigate(object sender, SelectionChangedEventArgs e)
        {
            if (Players is null) return;
            bool past = Nav.SelectedIndex == 1;
            PageTitle.Text = past ? "Past players" : "Active players";
            Show(past ? _past : _active);
        }

        private void OnFilter(object sender, TextChangedEventArgs e)
        {
            if (Players?.ItemsSource != null) ApplyFilter();
        }

        private void OnSelected(object sender, SelectionChangedEventArgs e)
        {
            if (Players.SelectedItem is Player p)
                PlayerSelected?.Invoke(this, new PlayerSelectedEventArgs(PlayerSelectedEventArgs.ChangeType.Selected, p));
        }

        private void OnCopy(object sender, RoutedEventArgs e)
        {
            if (Players.SelectedItem is Player p) System.Windows.Clipboard.SetText(p.UserId);
        }

        private void OnOpenProfile(object sender, RoutedEventArgs e)
        {
            if (Players.SelectedItem is Player p && !string.IsNullOrEmpty(p.UserId))
                Process.Start(new ProcessStartInfo($"https://vrchat.com/home/user/{Uri.EscapeDataString(p.UserId)}") { UseShellExecute = true });
        }
    }
}
