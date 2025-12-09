using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.ComponentModel;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Text;
using System.Data.Entity;
using System.Windows.Threading;

// disambiguate ValidationResult (there is System.Windows.Controls.ValidationResult too)
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;

namespace Rabota
{
    public partial class MainWindow : Window
    {
        private readonly SQL db = new SQL();
        private MainViewModel vm;
        private readonly string[] AllowedGenres = new[]
        {
            "Pop", "Rock", "Hip-Hop", "R&B", "Electronic", "Jazz", "Blues",
            "Country", "Folk", "Reggae", "Metal", "Classical", "Latin",
            "Soundtrack", "World"
        };

        // role flags
        private bool _isAdmin = false;
        private string _currentUsername = "";

        public MainWindow()
        {
            InitializeComponent();


            // Initialize VM and DataContext first (keeps original behaviour intact)
            vm = new MainViewModel();
            DataContext = vm;

            // Set sensible defaults for comboboxes (if present)
            try { SongsSortCombo.SelectedIndex = 0; } catch { }
            try { ArtistsSortCombo.SelectedIndex = 0; } catch { }
            try { AlbumsSortCombo.SelectedIndex = 0; } catch { }
            try { UsersSortCombo.SelectedIndex = 0; } catch { }

            // Delay showing LoginWindow until MainWindow is loaded and shown.
            this.Loaded += MainWindow_Loaded;
        }

        // Loaded handler: show login dialog with Owner = this (safe because window is shown)
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // detach handler to avoid re-entry
            this.Loaded -= MainWindow_Loaded;

            try
            {
                var login = new LoginWindow { Owner = this };
                var ok = login.ShowDialog();
                if (ok != true)
                {
                    // user cancelled login -> close application window
                    Close();
                    return;
                }

                _isAdmin = login.IsAdmin;
                _currentUsername = login.Username ?? "";

                // Apply role changes after UI is ready
                Dispatcher.BeginInvoke(new Action(ApplyRoleToUI), DispatcherPriority.Background);
            }
            catch (Exception ex)
            {
                _isAdmin = false;
                _currentUsername = "unknown";
                MessageBox.Show("Кіру терезесін ашу мүмкін болмады. Қолданушы режимінде іске қосылды.\n" +
                    "Қате: " + ex.Message, "Ескерту", MessageBoxButton.OK, MessageBoxImage.Warning);

                Dispatcher.BeginInvoke(new Action(ApplyRoleToUI), DispatcherPriority.Background);
            }
        }

        // Apply role (visibility / enabled) to UI controls
        private void ApplyRoleToUI()
        {
            Visibility buttonVisibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
            bool enabled = _isAdmin;

            // Songs
            try { if (SongsAddButton != null) { SongsAddButton.Visibility = buttonVisibility; SongsAddButton.IsEnabled = enabled; } } catch { }
            try { if (SongsEditButton != null) { SongsEditButton.Visibility = buttonVisibility; SongsEditButton.IsEnabled = enabled; } } catch { }
            try { if (SongsDeleteButton != null) { SongsDeleteButton.Visibility = buttonVisibility; SongsDeleteButton.IsEnabled = enabled; } } catch { }
            try
            {
                if (SongsList?.ContextMenu != null)
                {
                    SongsList.ContextMenu.Visibility = buttonVisibility;
                    SongsList.ContextMenu.IsEnabled = enabled;
                    foreach (var it in SongsList.ContextMenu.Items)
                        if (it is MenuItem mi) { mi.Visibility = buttonVisibility; mi.IsEnabled = enabled; }
                }
            }
            catch { }

            // Artists
            try { if (ArtistsAddButton != null) { ArtistsAddButton.Visibility = buttonVisibility; ArtistsAddButton.IsEnabled = enabled; } } catch { }
            try { if (ArtistsEditButton != null) { ArtistsEditButton.Visibility = buttonVisibility; ArtistsEditButton.IsEnabled = enabled; } } catch { }
            try { if (ArtistsDeleteButton != null) { ArtistsDeleteButton.Visibility = buttonVisibility; ArtistsDeleteButton.IsEnabled = enabled; } } catch { }
            try
            {
                if (ArtistsList?.ContextMenu != null)
                {
                    ArtistsList.ContextMenu.Visibility = buttonVisibility;
                    ArtistsList.ContextMenu.IsEnabled = enabled;
                    foreach (var it in ArtistsList.ContextMenu.Items)
                        if (it is MenuItem mi) { mi.Visibility = buttonVisibility; mi.IsEnabled = enabled; }
                }
            }
            catch { }

            // Albums
            try { if (AlbumsAddButton != null) { AlbumsAddButton.Visibility = buttonVisibility; AlbumsAddButton.IsEnabled = enabled; } } catch { }
            try { if (AlbumsEditButton != null) { AlbumsEditButton.Visibility = buttonVisibility; AlbumsEditButton.IsEnabled = enabled; } } catch { }
            try { if (AlbumsDeleteButton != null) { AlbumsDeleteButton.Visibility = buttonVisibility; AlbumsDeleteButton.IsEnabled = enabled; } } catch { }
            try
            {
                if (AlbumsList?.ContextMenu != null)
                {
                    AlbumsList.ContextMenu.Visibility = buttonVisibility;
                    AlbumsList.ContextMenu.IsEnabled = enabled;
                    foreach (var it in AlbumsList.ContextMenu.Items)
                        if (it is MenuItem mi) { mi.Visibility = buttonVisibility; mi.IsEnabled = enabled; }
                }
            }
            catch { }

            // Users
            try { if (UsersAddButton != null) { UsersAddButton.Visibility = buttonVisibility; UsersAddButton.IsEnabled = enabled; } } catch { }
            try { if (UsersEditButton != null) { UsersEditButton.Visibility = buttonVisibility; UsersEditButton.IsEnabled = enabled; } } catch { }
            try { if (UsersDeleteButton != null) { UsersDeleteButton.Visibility = buttonVisibility; UsersDeleteButton.IsEnabled = enabled; } } catch { }
            try
            {
                if (UsersList?.ContextMenu != null)
                {
                    UsersList.ContextMenu.Visibility = buttonVisibility;
                    UsersList.ContextMenu.IsEnabled = enabled;
                    foreach (var it in UsersList.ContextMenu.Items)
                        if (it is MenuItem mi) { mi.Visibility = buttonVisibility; mi.IsEnabled = enabled; }
                }
            }
            catch { }

            try
            {
                this.Title = _isAdmin
                    ? $"Музыкалық дерекқор — Admin ({_currentUsername})"
                    : $"Музыкалық дерекқор — User ({_currentUsername})";
            }
            catch { }
        }

        // DataAnnotations validate
        private bool TryValidateObject(object obj, out List<string> errors)
        {
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(obj, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();
            bool isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(obj, context, results, validateAllProperties: true);

            errors = results
                .Select(r => r.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            return isValid;
        }

        // Save handling with detailed messages
        private bool SaveChangesWithHandling()
        {
            try
            {
                db.SaveChanges();
                return true;
            }
            catch (DbEntityValidationException dbValEx)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Сақтау кезінде тексеру қателері:");
                foreach (var eve in dbValEx.EntityValidationErrors)
                {
                    sb.AppendLine($" - Нысан: {eve.Entry.Entity.GetType().Name}");
                    foreach (var ve in eve.ValidationErrors)
                    {
                        sb.AppendLine($"   • {ve.PropertyName}: {ve.ErrorMessage}");
                    }
                }
                MessageBox.Show(sb.ToString(), "Тексеру қатесі", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (SqlException sqlEx)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Дерекқор қатесі (SqlException):");
                foreach (SqlError err in sqlEx.Errors)
                {
                    sb.AppendLine($"  Код {err.Number}: {err.Message}");
                }
                MessageBox.Show(sb.ToString(), "Дерекқор қатесі", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                var msg = new StringBuilder();
                msg.AppendLine("Деректерді сақтаудағы қате:");
                msg.AppendLine(ex.Message);
                if (ex.InnerException != null)
                {
                    msg.AppendLine();
                    msg.AppendLine("Ішкі қате:");
                    msg.AppendLine(ex.InnerException.Message);
                    if (ex.InnerException.InnerException != null)
                        msg.AppendLine(ex.InnerException.InnerException.Message);
                }
                MessageBox.Show(msg.ToString(), "Қате", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return false;
        }

        // SearchBox handler (wired in XAML)
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = (SearchBox.Text ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(query))
            {
                ClearAllFilters();
                return;
            }

            if (vm?.SongsView is ICollectionView sv)
            {
                sv.Filter = obj => obj is Song s && $"{s.Title} {s.Artist?.Name} {s.Album?.Title} {s.genre} {s.Produced}".ToLower().Contains(query);
            }
            else
            {
                var songsView = CollectionViewSource.GetDefaultView(SongsList.ItemsSource) as ICollectionView;
                if (songsView != null)
                    songsView.Filter = obj => obj is Song s && $"{s.Title} {s.Artist?.Name} {s.Album?.Title} {s.genre} {s.Produced}".ToLower().Contains(query);
            }

            if (vm?.ArtistsView is ICollectionView av)
            {
                av.Filter = obj => obj is Artist a && $"{a.Name} {a.Country}".ToLower().Contains(query);
            }
            else
            {
                var artistsView = CollectionViewSource.GetDefaultView(ArtistsList.ItemsSource) as ICollectionView;
                if (artistsView != null)
                    artistsView.Filter = obj => obj is Artist a && $"{a.Name} {a.Country}".ToLower().Contains(query);
            }

            if (vm?.AlbumsView is ICollectionView alv)
            {
                alv.Filter = obj => obj is Album al && $"{al.Title} {al.Artist?.Name} {al.Label}".ToLower().Contains(query);
            }
            else
            {
                var albumsView = CollectionViewSource.GetDefaultView(AlbumsList.ItemsSource) as ICollectionView;
                if (albumsView != null)
                    albumsView.Filter = obj => obj is Album al && $"{al.Title} {al.Artist?.Name} {al.Label}".ToLower().Contains(query);
            }

            if (vm?.UsersView is ICollectionView uv)
            {
                uv.Filter = obj => obj is User u && $"{u.Name} {u.Country} {u.favoriteGenre} {u.SubscriptionType} {u.Song?.Title}".ToLower().Contains(query);
            }
            else
            {
                var usersView = CollectionViewSource.GetDefaultView(UsersList.ItemsSource) as ICollectionView;
                if (usersView != null)
                    usersView.Filter = obj => obj is User u && $"{u.Name} {u.Country} {u.favoriteGenre} {u.SubscriptionType} {u.Song?.Title}".ToLower().Contains(query);
            }
        }

        private void ClearAllFilters()
        {
            if (vm?.SongsView is ICollectionView sview) sview.Filter = null;
            if (vm?.ArtistsView is ICollectionView aview) aview.Filter = null;
            if (vm?.AlbumsView is ICollectionView alview) alview.Filter = null;
            if (vm?.UsersView is ICollectionView uview) uview.Filter = null;

            var views = new[] { SongsList, ArtistsList, AlbumsList, UsersList };
            foreach (var lv in views)
            {
                if (CollectionViewSource.GetDefaultView(lv.ItemsSource) is ICollectionView view)
                    view.Filter = null;
            }
        }

        // Helpers for sorting
        private string GetSelectedTag(ComboBox combo)
        {
            if (combo?.SelectedItem is ComboBoxItem it && it.Tag is string tag) return tag;
            return null;
        }

        private ListSortDirection GetDirectionFromToggle(ToggleButton toggle)
        {
            return toggle?.IsChecked == true ? ListSortDirection.Descending : ListSortDirection.Ascending;
        }

        private void SortDirToggle_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton tb) tb.Content = "↓";
        }
        private void SortDirToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton tb) tb.Content = "↑";
        }

        // Songs sorting apply/clear
        private void SongsApplySort_Click(object sender, RoutedEventArgs e)
        {
            var prop = GetSelectedTag(SongsSortCombo);
            if (string.IsNullOrWhiteSpace(prop)) return;
            vm.SongsSortProperty = prop;
            vm.SongsSortDirection = GetDirectionFromToggle(SongsSortDirToggle);
            CollectionViewSource.GetDefaultView(SongsList.ItemsSource)?.Refresh();
        }

        private void SongsClearSort_Click(object sender, RoutedEventArgs e)
        {
            vm.SongsSortProperty = nameof(Song.Tyndalymdar_sany);
            vm.SongsSortDirection = ListSortDirection.Descending;
            try { SongsSortCombo.SelectedIndex = 0; } catch { }
            if (SongsSortDirToggle != null) SongsSortDirToggle.IsChecked = true;
            CollectionViewSource.GetDefaultView(SongsList.ItemsSource)?.Refresh();
        }

        // Artists sorting apply/clear
        private void ArtistsApplySort_Click(object sender, RoutedEventArgs e)
        {
            var prop = GetSelectedTag(ArtistsSortCombo);
            if (string.IsNullOrWhiteSpace(prop)) return;
            vm.ArtistsSortProperty = prop;
            vm.ArtistsSortDirection = GetDirectionFromToggle(ArtistsSortDirToggle);
            CollectionViewSource.GetDefaultView(ArtistsList.ItemsSource)?.Refresh();
        }

        private void ArtistsClearSort_Click(object sender, RoutedEventArgs e)
        {
            vm.ArtistsSortProperty = nameof(Artist.Name);
            vm.ArtistsSortDirection = ListSortDirection.Ascending;
            try { ArtistsSortCombo.SelectedIndex = 0; } catch { }
            if (ArtistsSortDirToggle != null) ArtistsSortDirToggle.IsChecked = false;
            CollectionViewSource.GetDefaultView(ArtistsList.ItemsSource)?.Refresh();
        }

        // Albums sorting apply/clear
        private void AlbumsApplySort_Click(object sender, RoutedEventArgs e)
        {
            var prop = GetSelectedTag(AlbumsSortCombo);
            if (string.IsNullOrWhiteSpace(prop)) return;
            vm.AlbumsSortProperty = prop;
            vm.AlbumsSortDirection = GetDirectionFromToggle(AlbumsSortDirToggle);
            CollectionViewSource.GetDefaultView(AlbumsList.ItemsSource)?.Refresh();
        }

        private void AlbumsClearSort_Click(object sender, RoutedEventArgs e)
        {
            vm.AlbumsSortProperty = nameof(Album.Title);
            vm.AlbumsSortDirection = ListSortDirection.Ascending;
            try { AlbumsSortCombo.SelectedIndex = 0; } catch { }
            if (AlbumsSortDirToggle != null) AlbumsSortDirToggle.IsChecked = false;
            CollectionViewSource.GetDefaultView(AlbumsList.ItemsSource)?.Refresh();
        }

        // Users sorting apply/clear
        private void UsersApplySort_Click(object sender, RoutedEventArgs e)
        {
            var prop = GetSelectedTag(UsersSortCombo);
            if (string.IsNullOrWhiteSpace(prop)) return;
            vm.UsersSortProperty = prop;
            vm.UsersSortDirection = GetDirectionFromToggle(UsersSortDirToggle);
            CollectionViewSource.GetDefaultView(UsersList.ItemsSource)?.Refresh();
        }

        private void UsersClearSort_Click(object sender, RoutedEventArgs e)
        {
            vm.UsersSortProperty = nameof(User.Name);
            vm.UsersSortDirection = ListSortDirection.Ascending;
            try { UsersSortCombo.SelectedIndex = 0; } catch { }
            if (UsersSortDirToggle != null) UsersSortDirToggle.IsChecked = false;
            CollectionViewSource.GetDefaultView(UsersList.ItemsSource)?.Refresh();
        }

        // Sorting header clicks
        private void SongSort_Click(object sender, RoutedEventArgs e)
        {
            if (vm == null) return;
            if (sender is Button btn && btn.Tag is string prop)
            {
                vm.ToggleSortForSongs(prop);
                CollectionViewSource.GetDefaultView(SongsList.ItemsSource)?.Refresh();
            }
        }

        private void ArtistSort_Click(object sender, RoutedEventArgs e)
        {
            if (vm == null) return;
            if (sender is Button btn && btn.Tag is string prop)
            {
                vm.ToggleSortForArtists(prop);
                CollectionViewSource.GetDefaultView(ArtistsList.ItemsSource)?.Refresh();
            }
        }

        private void AlbumSort_Click(object sender, RoutedEventArgs e)
        {
            if (vm == null) return;
            if (sender is Button btn && btn.Tag is string prop)
            {
                vm.ToggleSortForAlbums(prop);
                CollectionViewSource.GetDefaultView(AlbumsList.ItemsSource)?.Refresh();
            }
        }

        private void UserSort_Click(object sender, RoutedEventArgs e)
        {
            if (vm == null) return;
            if (sender is Button btn && btn.Tag is string prop)
            {
                vm.ToggleSortForUsers(prop);
                CollectionViewSource.GetDefaultView(UsersList.ItemsSource)?.Refresh();
            }
        }

        // ---------- CRUD (with role checks) ----------
        private void AddSong_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жаңа жазба қоса алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var newSong = new Song();
            if (ShowSongEditorWindow(newSong, isNew: true)) vm.ReloadSongs();
        }

        private void EditSong_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;
            Song song = SongsList.SelectedItem as Song;
            if (song == null) { MessageBox.Show("Өңдеу үшін әнді таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (ShowSongEditorWindow(song, isNew: false))
                CollectionViewSource.GetDefaultView(SongsList.ItemsSource)?.Refresh();
        }

        private void DeleteSong_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жоя алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var song = SongsList.SelectedItem as Song;
            if (song == null) { MessageBox.Show("Жою үшін әнді таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (MessageBox.Show($"'{song.Title}' әнін жоюды растайсыз ба?", "Жоюды растаңыз", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try
            {
                try { if (db.Entry(song).State == System.Data.Entity.EntityState.Detached) db.Songs.Attach(song); } catch { }
                db.Songs.Remove(song);
                if (SaveChangesWithHandling()) vm.Songs.Remove(song);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Жою кезіндегі қате: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddArtist_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жаңа жазба қоса алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var newArtist = new Artist();
            if (ShowArtistEditorWindow(newArtist, isNew: true)) vm.ReloadArtists();
        }

        private void EditArtist_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;
            var artist = ArtistsList.SelectedItem as Artist;
            if (artist == null) { MessageBox.Show("Өңдеу үшін орындаушыны таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (ShowArtistEditorWindow(artist, isNew: false)) CollectionViewSource.GetDefaultView(ArtistsList.ItemsSource)?.Refresh();
        }

        private void DeleteArtist_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жоя алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var artist = ArtistsList.SelectedItem as Artist;
            if (artist == null) { MessageBox.Show("Жою үшін орындаушыны таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (MessageBox.Show($"'{artist.Name}' орындаушысын жоюды растайсыз ба?", "Жоюды растаңыз", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try { try { if (db.Entry(artist).State == System.Data.Entity.EntityState.Detached) db.Artists.Attach(artist); } catch { } db.Artists.Remove(artist); if (SaveChangesWithHandling()) vm.Artists.Remove(artist); }
            catch (Exception ex) { MessageBox.Show("Жою кезіндегі қате: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void AddAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жаңа жазба қоса алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var newAlbum = new Album { Released = DateTime.Today };
            if (ShowAlbumEditorWindow(newAlbum, isNew: true)) vm.ReloadAlbums();
        }

        private void EditAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;
            var album = AlbumsList.SelectedItem as Album;
            if (album == null) { MessageBox.Show("Өңдеу үшін альбомды таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (ShowAlbumEditorWindow(album, isNew: false)) CollectionViewSource.GetDefaultView(AlbumsList.ItemsSource)?.Refresh();
        }

        private void DeleteAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жоя алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var album = AlbumsList.SelectedItem as Album;
            if (album == null) { MessageBox.Show("Жою үшін альбомды таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (MessageBox.Show($"'{album.Title}' альбомын жоюды растайсыз ба?", "Жоюды растаңыз", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try { try { if (db.Entry(album).State == System.Data.Entity.EntityState.Detached) db.Albums.Attach(album); } catch { } db.Albums.Remove(album); if (SaveChangesWithHandling()) vm.Albums.Remove(album); }
            catch (Exception ex) { MessageBox.Show("Жою кезіндегі қате: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жаңа жазба қоса алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var newUser = new User { SubscriptionType = "" };
            if (ShowUserEditorWindow(newUser, isNew: true)) vm.ReloadUsers();
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;
            var user = UsersList.SelectedItem as User;
            if (user == null) { MessageBox.Show("Өңдеу үшін қолданушыны таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (ShowUserEditorWindow(user, isNew: false)) CollectionViewSource.GetDefaultView(UsersList.ItemsSource)?.Refresh();
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) { MessageBox.Show("Тек админ жоя алады.", "Қатынау шектеулі", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var user = UsersList.SelectedItem as User;
            if (user == null) { MessageBox.Show("Жою үшін қолданушыны таңдаңыз.", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (MessageBox.Show($"'{user.Name}' қолданушысын жоюды растайсыз ба?", "Жоюды растаңыз", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try { try { if (db.Entry(user).State == System.Data.Entity.EntityState.Detached) db.Users.Attach(user); } catch { } db.Users.Remove(user); if (SaveChangesWithHandling()) vm.Users.Remove(user); }
            catch (Exception ex) { MessageBox.Show("Жою кезіндегі қате: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        // ------------------ Editor windows ------------------

        private bool ShowSongEditorWindow(Song song, bool isNew)
        {
            var win = new Window { Title = isNew ? "Жаңа ән қосу" : "Әнді өзгерту", Width = 520, Height = 760, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this };
            var scroll = new ScrollViewer();
            var stack = new StackPanel { Margin = new Thickness(20) };

            var tbTitle = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = song.Title ?? "" };
            var cbArtist = new ComboBox { ItemsSource = vm.Artists, DisplayMemberPath = "Name", Margin = new Thickness(0, 8, 0, 8) };
            if (song.ArtistId != 0) cbArtist.SelectedItem = vm.Artists.FirstOrDefault(a => a.ArtistId == song.ArtistId);

            var cbAlbum = new ComboBox { DisplayMemberPath = "Title", Margin = new Thickness(0, 8, 0, 8) };
            cbAlbum.ItemsSource = vm.Albums.ToList();
            if (song.AlbumId != null) cbAlbum.SelectedItem = vm.Albums.FirstOrDefault(al => al.AlbumId == song.AlbumId);

            cbArtist.SelectionChanged += (s, e) =>
            {
                var sel = cbArtist.SelectedItem as Artist;
                if (sel != null)
                    cbAlbum.ItemsSource = vm.Albums.Where(a => a.ArtistId == sel.ArtistId).ToList();
                else
                    cbAlbum.ItemsSource = vm.Albums.ToList();
            };

            var cbGenre = new ComboBox { ItemsSource = AllowedGenres, Margin = new Thickness(0, 8, 0, 8) };
            if (!string.IsNullOrEmpty(song.genre))
            {
                int idx = Array.IndexOf(AllowedGenres, song.genre);
                cbGenre.SelectedIndex = idx >= 0 ? idx : 0;
            }
            else cbGenre.SelectedIndex = 0;

            var tbProduced = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = song.Produced ?? "" };
            var tbDuration = new TextBox { Margin = new Thickness(0, 8, 0, 8), ToolTip = "Мысалы: 03:45", Text = song.Duration != TimeSpan.Zero ? song.Duration.ToString(@"mm\:ss") : "" };
            var tbPlays = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = song.Tyndalymdar_sany?.ToString() ?? "" };

            stack.Children.Add(new TextBlock { Text = isNew ? "ЖАҢА ӘН ҚОСУ" : "ӘНДІ ӨҢДЕУ", FontSize = 22, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 12) });
            stack.Children.Add(new TextBlock { Text = "Атауы*:" }); stack.Children.Add(tbTitle);
            stack.Children.Add(new TextBlock { Text = "Орындаушы*:" }); stack.Children.Add(cbArtist);
            stack.Children.Add(new TextBlock { Text = "Альбом:" }); stack.Children.Add(cbAlbum);
            stack.Children.Add(new TextBlock { Text = "Жанр*:" }); stack.Children.Add(cbGenre);
            stack.Children.Add(new TextBlock { Text = "Продюсер:" }); stack.Children.Add(tbProduced);
            stack.Children.Add(new TextBlock { Text = "Ұзақтығы* (мм:сс):" }); stack.Children.Add(tbDuration);
            stack.Children.Add(new TextBlock { Text = "Тыңдалымдар саны:" }); stack.Children.Add(tbPlays);

            var btnSave = new Button
            {
                Content = "САҚТАУ",
                Width = 250,
                Height = 60,
                Margin = new Thickness(0, 30, 0, 0),
                FontSize = 20,
                Background = Brushes.SeaGreen,
                Foreground = Brushes.White,
                FontWeight = FontWeights.Normal
            };

            btnSave.Click += (s, e) =>
            {
                song.Title = tbTitle.Text?.Trim();
                if (string.IsNullOrWhiteSpace(song.Title))
                {
                    MessageBox.Show("Ән атауы керек!", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cbArtist.SelectedItem is Artist selectedArtist)
                    song.ArtistId = selectedArtist.ArtistId;
                else
                {
                    MessageBox.Show("Орындаушыны таңдаңыз!", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                song.AlbumId = (cbAlbum.SelectedItem as Album)?.AlbumId;
                song.genre = cbGenre.SelectedItem?.ToString();
                song.Produced = string.IsNullOrWhiteSpace(tbProduced.Text) ? null : tbProduced.Text.Trim();

                if (!TimeSpan.TryParseExact(tbDuration.Text, @"mm\:ss", null, out TimeSpan dur))
                {
                    MessageBox.Show("Ұзақтықты дұрыс форматта енгізіңіз: мм:сс", "Қате", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                song.Duration = dur;

                if (long.TryParse(tbPlays.Text, out long plays))
                    song.Tyndalymdar_sany = plays;
                else
                    song.Tyndalymdar_sany = null;

                if (!TryValidateObject(song, out List<string> errs))
                {
                    MessageBox.Show(string.Join("\n", errs), "Тексеру қатесі", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    if (isNew)
                        db.Songs.Add(song);
                    else
                    {
                        if (db.Entry(song).State == System.Data.Entity.EntityState.Detached)
                        {
                            var stub = new Song { SongId = song.SongId };
                            db.Songs.Attach(stub);
                            db.Entry(stub).CurrentValues.SetValues(song);
                        }
                        else
                            db.Entry(song).State = System.Data.Entity.EntityState.Modified;
                    }

                    if (SaveChangesWithHandling())
                    {
                        if (isNew)
                        {
                            vm.Songs.Add(song);
                            MessageBox.Show("Ән сәтті сақталды.", "", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            vm.ReloadSongs();
                            MessageBox.Show("Өзгерістер сақталды.", "Сәтті", MessageBoxButton.OK, MessageBoxImage.Information);
                        }

                        win.DialogResult = true;
                        win.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Сақтау кезінде қате орын алды: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };

            stack.Children.Add(btnSave);
            scroll.Content = stack;
            win.Content = scroll;
            return win.ShowDialog() ?? false;
        }

        private bool ShowArtistEditorWindow(Artist artist, bool isNew)
        {
            var win = new Window { Title = isNew ? "Жаңа орындаушы қосу" : "Орындаушыны өзгерту", Width = 460, Height = 650, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this };
            var stack = new StackPanel { Margin = new Thickness(25) };
            var tbName = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = artist.Name };
            var tbCountry = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = artist.Country };
            var dpBirth = new DatePicker { Margin = new Thickness(0, 8, 0, 8), SelectedDate = artist.BirthDate };
            var tbDebut = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = artist.Debuted == 0 ? "" : artist.Debuted.ToString() };
            var tbFollowers = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = artist.Followers.ToString() };
            var tbMonthly = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = artist.Songy_aida_tyndagandar_sany.ToString() };

            stack.Children.Add(new TextBlock { Text = isNew ? "ЖАҢА ОРЫНДАУШЫ" : "ОРЫНДАУШЫНЫ ӨҢДЕУ", FontSize = 26, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 30) });
            stack.Children.Add(new TextBlock { Text = "Аты*:" }); stack.Children.Add(tbName);
            stack.Children.Add(new TextBlock { Text = "Елі*:" }); stack.Children.Add(tbCountry);
            stack.Children.Add(new TextBlock { Text = "Туған күні" }); stack.Children.Add(dpBirth);
            stack.Children.Add(new TextBlock { Text = "Дебют жасаған жылы*:" }); stack.Children.Add(tbDebut);
            stack.Children.Add(new TextBlock { Text = "Жазылушылар саны*:" }); stack.Children.Add(tbFollowers);
            stack.Children.Add(new TextBlock { Text = "Соңғы айдағы тыңдаушылар саны*:" }); stack.Children.Add(tbMonthly);

            var btn = new Button { Content = "САҚТАУ", Width = 250, Height = 60, Margin = new Thickness(0, 30, 0, 0), FontSize = 20, Background = Brushes.DarkBlue, Foreground = Brushes.White };
            btn.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(tbName.Text) || string.IsNullOrWhiteSpace(tbCountry.Text))
                {
                    MessageBox.Show("Аты мен елі міндетті!", "Қате", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int debut = 0;
                if (!string.IsNullOrWhiteSpace(tbDebut.Text))
                {
                    if (!int.TryParse(tbDebut.Text, out debut))
                        debut = DateTime.Now.Year;
                }
                long followers = 0;
                long.TryParse(tbFollowers.Text, out followers);
                long monthly = 0;
                long.TryParse(tbMonthly.Text, out monthly);

                artist.Name = tbName.Text.Trim();
                artist.Country = tbCountry.Text.Trim();
                artist.BirthDate = dpBirth.SelectedDate;
                artist.Debuted = debut;
                artist.Followers = followers;
                artist.Songy_aida_tyndagandar_sany = monthly;

                if (!TryValidateObject(artist, out List<string> valErrors))
                {
                    MessageBox.Show("Тексеру қатесі:\n" + string.Join("\n", valErrors), "Тексеру қатесі", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    if (isNew)
                    {
                        db.Artists.Add(artist);
                        if (SaveChangesWithHandling()) { vm.ReloadArtists(); MessageBox.Show("Орындаушы сәтті қосылды!", "Сәтті", MessageBoxButton.OK, MessageBoxImage.Information); win.Close(); }
                    }
                    else
                    {
                        try { if (db.Entry(artist).State == System.Data.Entity.EntityState.Detached) db.Artists.Attach(artist); db.Entry(artist).State = System.Data.Entity.EntityState.Modified; } catch { }
                        if (SaveChangesWithHandling()) { MessageBox.Show("Өзгерістер сақталды.", "Сәтті", MessageBoxButton.OK, MessageBoxImage.Information); win.Close(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Сақтау кезіндегі қате: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error); }
            };
            stack.Children.Add(btn);
            win.Content = stack;
            win.ShowDialog();
            return !string.IsNullOrWhiteSpace(artist.Name);
        }

        private bool ShowAlbumEditorWindow(Album album, bool isNew)
        {
            var win = new Window { Title = isNew ? "Жаңа альбом қосу" : "Альбомды өзгерту", Width = 460, Height = 650, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this };
            var stack = new StackPanel { Margin = new Thickness(25) };
            var tbTitle = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = album.Title };
            var cbArtist = new ComboBox { ItemsSource = vm.Artists, DisplayMemberPath = "Name", Margin = new Thickness(0, 8, 0, 8) };
            if (album.ArtistId != 0) cbArtist.SelectedItem = vm.Artists.FirstOrDefault(a => a.ArtistId == album.ArtistId);
            var dpRelease = new DatePicker { Margin = new Thickness(0, 8, 0, 8), SelectedDate = album.Released };
            var tbTracks = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = album.totalTracks.ToString() };
            var tbLabel = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = album.Label ?? "" };
            var tbReviews = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = album.Pikirler_sany?.ToString() ?? "" };

            stack.Children.Add(new TextBlock { Text = isNew ? "ЖАҢА АЛЬБОМ" : "АЛЬБОМДЫ ӨҢДЕУ", FontSize = 26, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 30) });
            stack.Children.Add(new TextBlock { Text = "Атауы*:" }); stack.Children.Add(tbTitle);
            stack.Children.Add(new TextBlock { Text = "Орындаушы*:" }); stack.Children.Add(cbArtist);
            stack.Children.Add(new TextBlock { Text = "Шыққан күні*:" }); stack.Children.Add(dpRelease);
            stack.Children.Add(new TextBlock { Text = "Тректер саны*:" }); stack.Children.Add(tbTracks);
            stack.Children.Add(new TextBlock { Text = "Лейбл:" }); stack.Children.Add(tbLabel);
            stack.Children.Add(new TextBlock { Text = "Пікірлер саны:" }); stack.Children.Add(tbReviews);

            var btn = new Button { Content = "САҚТАУ", Width = 250, Height = 60, Margin = new Thickness(0, 30, 0, 0), FontSize = 20, Background = Brushes.Purple, Foreground = Brushes.White };
            btn.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(tbTitle.Text) || cbArtist.SelectedItem == null) { MessageBox.Show("Атауы мен орындаушы міндетті!", "Қате", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                if (!int.TryParse(tbTracks.Text, out int tracks)) { MessageBox.Show("Тректер саны дұрыс енгізілмеген!", "Қате", MessageBoxButton.OK, MessageBoxImage.Error); return; }

                int? reviews = null;
                if (!string.IsNullOrWhiteSpace(tbReviews.Text))
                {
                    if (int.TryParse(tbReviews.Text, out int parsedReviews)) reviews = parsedReviews;
                    else { MessageBox.Show("Пікірлер саны тек сан болуы керек!", "Қате", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                }

                album.Title = tbTitle.Text.Trim();
                album.ArtistId = (cbArtist.SelectedItem as Artist).ArtistId;
                album.Released = dpRelease.SelectedDate ?? DateTime.Today;
                album.totalTracks = tracks;
                album.Label = string.IsNullOrWhiteSpace(tbLabel.Text) ? null : tbLabel.Text.Trim();
                album.Pikirler_sany = reviews;

                if (!TryValidateObject(album, out List<string> valErrors)) { MessageBox.Show("Тексеру қатесі:\n" + string.Join("\n", valErrors), "Тексеру қатесі", MessageBoxButton.OK, MessageBoxImage.Error); return; }

                try
                {
                    if (isNew)
                    {
                        db.Albums.Add(album);
                        if (SaveChangesWithHandling()) { vm.ReloadAlbums(); MessageBox.Show("Альбом қосылды!", "Сәтті", MessageBoxButton.OK, MessageBoxImage.Information); win.Close(); }
                    }
                    else
                    {
                        try { if (db.Entry(album).State == System.Data.Entity.EntityState.Detached) db.Albums.Attach(album); db.Entry(album).State = System.Data.Entity.EntityState.Modified; } catch { }
                        if (SaveChangesWithHandling()) { MessageBox.Show("Өзгерістер сақталды.", "Сәтті", MessageBoxButton.OK, MessageBoxImage.Information); win.Close(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Сақтау кезіндегі қате: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error); }
            };
            stack.Children.Add(btn);
            win.Content = stack;
            win.ShowDialog();
            return !string.IsNullOrWhiteSpace(album.Title);
        }

        private bool ShowUserEditorWindow(User user, bool isNew)
        {
            var win = new Window { Title = isNew ? "Жаңа қолданушы қосу" : "Пайдаланушыны өзгерту", Width = 520, Height = 480, WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = this };
            var stack = new StackPanel { Margin = new Thickness(20) };

            var tbName = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = user.Name };
            var tbCountry = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = user.Country ?? "" };

            List<Song> allSongsForCombo;
            try
            {
                using (var dbLocal = new SQL())
                {
                    allSongsForCombo = dbLocal.Songs
                                             .Include(s => s.Artist)
                                             .Include(s => s.Album)
                                             .AsNoTracking()
                                             .OrderBy(s => s.Title)
                                             .ToList();
                }
            }
            catch
            {
                allSongsForCombo = vm.Songs?.ToList() ?? new List<Song>();
            }

            var songsCollectionView = new ListCollectionView(allSongsForCombo) { Filter = null };
            var cbSong = new ComboBox
            {
                ItemsSource = songsCollectionView,
                DisplayMemberPath = "DisplayName",
                SelectedValuePath = "SongId",
                Margin = new Thickness(0, 8, 0, 8),
                IsSynchronizedWithCurrentItem = false
            };

            if (user.FavoriteSongId != null)
            {
                try { cbSong.SelectedValue = user.FavoriteSongId; } catch { }
            }

            var genreList = new List<string> { "" };
            genreList.AddRange(AllowedGenres);
            var cbGenre = new ComboBox { ItemsSource = genreList, Margin = new Thickness(0, 8, 0, 8) };
            if (!string.IsNullOrEmpty(user.favoriteGenre))
            {
                int idx = genreList.IndexOf(user.favoriteGenre);
                cbGenre.SelectedIndex = idx >= 0 ? idx : 0;
            }
            else cbGenre.SelectedIndex = 0;

            var tbSub = new TextBox { Margin = new Thickness(0, 8, 0, 8), Text = user.SubscriptionType ?? "" };

            stack.Children.Add(new TextBlock { Text = isNew ? "ЖАҢА ҚОЛДАНУШЫ" : "ҚОЛДАНУШЫНЫ ӨҢДЕУ", FontSize = 22, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 20) });
            stack.Children.Add(new TextBlock { Text = "Аты*:" }); stack.Children.Add(tbName);
            stack.Children.Add(new TextBlock { Text = "Елі:" }); stack.Children.Add(tbCountry);
            stack.Children.Add(new TextBlock { Text = "Сүйікті әні:" }); stack.Children.Add(cbSong);
            stack.Children.Add(new TextBlock { Text = "Сүйікті жанры:" }); stack.Children.Add(cbGenre);
            stack.Children.Add(new TextBlock { Text = "Жазылу түрі * (Free/Premium):" }); stack.Children.Add(tbSub);

            var btn = new Button { Content = "САҚТАУ", Width = 220, Height = 48, Margin = new Thickness(0, 20, 0, 0), FontSize = 16, Background = Brushes.Maroon, Foreground = Brushes.White };
            btn.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(tbName.Text)) { MessageBox.Show("Аты міндетті!", "Қате", MessageBoxButton.OK, MessageBoxImage.Error); return; }
                if (string.IsNullOrWhiteSpace(tbSub.Text)) { MessageBox.Show("Жазылу түрін көрсетіңіз (мысалы: Free).", "Қате", MessageBoxButton.OK, MessageBoxImage.Error); return; }

                user.Name = tbName.Text.Trim();
                user.Country = string.IsNullOrWhiteSpace(tbCountry.Text) ? null : tbCountry.Text.Trim();

                if (cbSong.SelectedValue != null)
                {
                    try { user.FavoriteSongId = Convert.ToInt32(cbSong.SelectedValue); }
                    catch { user.FavoriteSongId = (cbSong.SelectedItem as Song)?.SongId; }
                }
                else user.FavoriteSongId = null;

                var selGenre = cbGenre.SelectedItem as string;
                user.favoriteGenre = string.IsNullOrWhiteSpace(selGenre) ? null : selGenre;
                user.SubscriptionType = string.IsNullOrWhiteSpace(tbSub.Text) ? "Free" : tbSub.Text.Trim();

                if (!TryValidateObject(user, out List<string> valErrors))
                {
                    MessageBox.Show("Тексеру қатесі:\n" + string.Join("\n", valErrors), "Тексеру қатесі", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    if (isNew)
                    {
                        db.Users.Add(user);
                        if (SaveChangesWithHandling())
                        {
                            vm.ReloadUsers();
                            MessageBox.Show("Қолданушы сәтті қосылды!", "Сәтті", MessageBoxButton.OK, MessageBoxImage.Information);
                            win.Close();
                        }
                    }
                    else
                    {
                        try { if (db.Entry(user).State == System.Data.Entity.EntityState.Detached) db.Users.Attach(user); db.Entry(user).State = System.Data.Entity.EntityState.Modified; } catch { }
                        if (SaveChangesWithHandling())
                        {
                            vm.ReloadUsers();
                            MessageBox.Show("Өзгерістер сақталды.", "Сәтті", MessageBoxButton.OK, MessageBoxImage.Information);
                            win.Close();
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Сақтау кезінде қате орын алды: " + ex.Message, "Қате", MessageBoxButton.OK, MessageBoxImage.Error); }
            };
            stack.Children.Add(btn);
            win.Content = new ScrollViewer { Content = stack };
            win.ShowDialog();
            return !string.IsNullOrWhiteSpace(user.Name);
        }

        // End of class
    }
}