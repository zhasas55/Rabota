using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Data.Entity; // Для Include/AsNoTracking в EF6
using System.Collections.Generic;

namespace Rabota
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Song> _songs;
        private ObservableCollection<Artist> _artists;
        private ObservableCollection<Album> _albums;
        private ObservableCollection<User> _users;

        // --- NEW: ICollectionView для каждого списка (сорттау үшін) ---
        public ICollectionView SongsView { get; private set; }
        public ICollectionView ArtistsView { get; private set; }
        public ICollectionView AlbumsView { get; private set; }
        public ICollectionView UsersView { get; private set; }

        // --- NEW: Sort state for Songs (defaults per your request) ---
        private string _songsSortProperty = nameof(Song.Tyndalymdar_sany); // default: тыңдалымдар саны
        public string SongsSortProperty
        {
            get => _songsSortProperty;
            set
            {
                if (_songsSortProperty == value) return;
                _songsSortProperty = value;
                OnPropertyChanged(nameof(SongsSortProperty));
                ApplySongsSorting();
            }
        }
        private ListSortDirection _songsSortDirection = ListSortDirection.Descending; // default: көптен азға
        public ListSortDirection SongsSortDirection
        {
            get => _songsSortDirection;
            set
            {
                if (_songsSortDirection == value) return;
                _songsSortDirection = value;
                OnPropertyChanged(nameof(SongsSortDirection));
                ApplySongsSorting();
            }
        }

        // --- NEW: Sort state for Artists ---
        private string _artistsSortProperty = nameof(Artist.Name); // default: аты бойынша
        public string ArtistsSortProperty
        {
            get => _artistsSortProperty;
            set
            {
                if (_artistsSortProperty == value) return;
                _artistsSortProperty = value;
                OnPropertyChanged(nameof(ArtistsSortProperty));
                ApplyArtistsSorting();
            }
        }
        private ListSortDirection _artistsSortDirection = ListSortDirection.Ascending; // default: A..Z
        public ListSortDirection ArtistsSortDirection
        {
            get => _artistsSortDirection;
            set
            {
                if (_artistsSortDirection == value) return;
                _artistsSortDirection = value;
                OnPropertyChanged(nameof(ArtistsSortDirection));
                ApplyArtistsSorting();
            }
        }

        // --- NEW: Sort state for Albums ---
        private string _albumsSortProperty = nameof(Album.Title); // default: атауы (алфавит)
        public string AlbumsSortProperty
        {
            get => _albumsSortProperty;
            set
            {
                if (_albumsSortProperty == value) return;
                _albumsSortProperty = value;
                OnPropertyChanged(nameof(AlbumsSortProperty));
                ApplyAlbumsSorting();
            }
        }
        private ListSortDirection _albumsSortDirection = ListSortDirection.Ascending; // default: A..Z
        public ListSortDirection AlbumsSortDirection
        {
            get => _albumsSortDirection;
            set
            {
                if (_albumsSortDirection == value) return;
                _albumsSortDirection = value;
                OnPropertyChanged(nameof(AlbumsSortDirection));
                ApplyAlbumsSorting();
            }
        }

        // --- NEW: Sort state for Users ---
        private string _usersSortProperty = nameof(User.Name); // default: аты бойынша
        public string UsersSortProperty
        {
            get => _usersSortProperty;
            set
            {
                if (_usersSortProperty == value) return;
                _usersSortProperty = value;
                OnPropertyChanged(nameof(UsersSortProperty));
                ApplyUsersSorting();
            }
        }
        private ListSortDirection _usersSortDirection = ListSortDirection.Ascending;
        public ListSortDirection UsersSortDirection
        {
            get => _usersSortDirection;
            set
            {
                if (_usersSortDirection == value) return;
                _usersSortDirection = value;
                OnPropertyChanged(nameof(UsersSortDirection));
                ApplyUsersSorting();
            }
        }

        // Existing collections properties — keep previous behavior but create/update views on set
        public ObservableCollection<Song> Songs
        {
            get => _songs;
            set
            {
                if (_songs == value) return;
                _songs = value;
                OnPropertyChanged(nameof(Songs));
                CreateOrRefreshSongsView();
            }
        }

        public ObservableCollection<Artist> Artists
        {
            get => _artists;
            set
            {
                if (_artists == value) return;
                _artists = value;
                OnPropertyChanged(nameof(Artists));
                CreateOrRefreshArtistsView();
            }
        }

        public ObservableCollection<Album> Albums
        {
            get => _albums;
            set
            {
                if (_albums == value) return;
                _albums = value;
                OnPropertyChanged(nameof(Albums));
                CreateOrRefreshAlbumsView();
            }
        }

        public ObservableCollection<User> Users
        {
            get => _users;
            set
            {
                if (_users == value) return;
                _users = value;
                OnPropertyChanged(nameof(Users));
                CreateOrRefreshUsersView();
            }
        }

        public MainViewModel()
        {
            // Первичная загрузка (сохраняем прежнюю логику)
            ReloadAll();
        }

        public void ReloadAll()
        {
            ReloadSongs();
            ReloadArtists();
            ReloadAlbums();
            ReloadUsers();
        }

        public void ReloadSongs()
        {
            using (var db = new SQL())
            {
                // Eager load Artist и Album, не трекать объекты (AsNoTracking) — безопасно для UI
                var list = db.Songs
                             .Include(s => s.Artist)
                             .Include(s => s.Album)
                             .AsNoTracking()
                             .ToList();
                Songs = new ObservableCollection<Song>(list);
            }
        }

        public void ReloadArtists()
        {
            using (var db = new SQL())
            {
                var list = db.Artists
                             .AsNoTracking()
                             .ToList();
                Artists = new ObservableCollection<Artist>(list);
            }
        }

        public void ReloadAlbums()
        {
            using (var db = new SQL())
            {
                var list = db.Albums
                             .Include(a => a.Artist)
                             .AsNoTracking()
                             .ToList();
                Albums = new ObservableCollection<Album>(list);
            }
        }

        public void ReloadUsers()
        {
            using (var db = new SQL())
            {
                var list = db.Users
                             .Include(u => u.Song)
                             .AsNoTracking()
                             .ToList();
                Users = new ObservableCollection<User>(list);
            }
        }

        // --- NEW: Create / refresh views and apply sorting ---
        private void CreateOrRefreshSongsView()
        {
            if (Songs == null) { SongsView = null; OnPropertyChanged(nameof(SongsView)); return; }
            SongsView = CollectionViewSource.GetDefaultView(Songs);
            // No filter per your request; only sorting
            ApplySongsSorting();
            OnPropertyChanged(nameof(SongsView));
        }

        private void CreateOrRefreshArtistsView()
        {
            if (Artists == null) { ArtistsView = null; OnPropertyChanged(nameof(ArtistsView)); return; }
            ArtistsView = CollectionViewSource.GetDefaultView(Artists);
            ApplyArtistsSorting();
            OnPropertyChanged(nameof(ArtistsView));
        }

        private void CreateOrRefreshAlbumsView()
        {
            if (Albums == null) { AlbumsView = null; OnPropertyChanged(nameof(AlbumsView)); return; }
            AlbumsView = CollectionViewSource.GetDefaultView(Albums);
            ApplyAlbumsSorting();
            OnPropertyChanged(nameof(AlbumsView));
        }

        private void CreateOrRefreshUsersView()
        {
            if (Users == null) { UsersView = null; OnPropertyChanged(nameof(UsersView)); return; }
            UsersView = CollectionViewSource.GetDefaultView(Users);
            ApplyUsersSorting();
            OnPropertyChanged(nameof(UsersView));
        }

        // --- NEW: Apply sorting logic per list ---
        private void ApplySongsSorting()
        {
            if (SongsView == null) return;
            using (SongsView.DeferRefresh())
            {
                SongsView.SortDescriptions.Clear();

                // Allowed sorts for songs:
                // 1) Tyndalymdar_sany (plays count)
                // 2) Duration
                // 3) Title
                // Default map property names to actual properties
                switch (SongsSortProperty)
                {
                    case nameof(Song.Tyndalymdar_sany):
                        SongsView.SortDescriptions.Add(new SortDescription(nameof(Song.Tyndalymdar_sany), SongsSortDirection));
                        break;
                    case nameof(Song.Duration):
                        SongsView.SortDescriptions.Add(new SortDescription(nameof(Song.Duration), SongsSortDirection));
                        break;
                    case nameof(Song.Title):
                    default:
                        SongsView.SortDescriptions.Add(new SortDescription(nameof(Song.Title), SongsSortDirection));
                        break;
                }
            }
        }

        private void ApplyArtistsSorting()
        {
            if (ArtistsView == null) return;
            using (ArtistsView.DeferRefresh())
            {
                ArtistsView.SortDescriptions.Clear();

                // Allowed sorts for artists:
                // 1) Name
                // 2) BirthDate
                // 3) Debuted
                // 4) Followers
                // 5) Songy_aida_tyndagandar_sany
                switch (ArtistsSortProperty)
                {
                    case nameof(Artist.BirthDate):
                        ArtistsView.SortDescriptions.Add(new SortDescription(nameof(Artist.BirthDate), ArtistsSortDirection));
                        break;
                    case nameof(Artist.Debuted):
                        ArtistsView.SortDescriptions.Add(new SortDescription(nameof(Artist.Debuted), ArtistsSortDirection));
                        break;
                    case nameof(Artist.Followers):
                        ArtistsView.SortDescriptions.Add(new SortDescription(nameof(Artist.Followers), ArtistsSortDirection));
                        break;
                    case nameof(Artist.Songy_aida_tyndagandar_sany):
                        ArtistsView.SortDescriptions.Add(new SortDescription(nameof(Artist.Songy_aida_tyndagandar_sany), ArtistsSortDirection));
                        break;
                    case nameof(Artist.Name):
                    default:
                        ArtistsView.SortDescriptions.Add(new SortDescription(nameof(Artist.Name), ArtistsSortDirection));
                        break;
                }
            }
        }

        private void ApplyAlbumsSorting()
        {
            if (AlbumsView == null) return;
            using (AlbumsView.DeferRefresh())
            {
                AlbumsView.SortDescriptions.Clear();

                // Allowed sorts for albums:
                // 1) Title (alphabet)
                // 2) Released (date)
                // 3) totalTracks
                // 4) Pikirler_sany
                switch (AlbumsSortProperty)
                {
                    case nameof(Album.Released):
                        AlbumsView.SortDescriptions.Add(new SortDescription(nameof(Album.Released), AlbumsSortDirection));
                        break;
                    case nameof(Album.totalTracks):
                        AlbumsView.SortDescriptions.Add(new SortDescription(nameof(Album.totalTracks), AlbumsSortDirection));
                        break;
                    case nameof(Album.Pikirler_sany):
                        AlbumsView.SortDescriptions.Add(new SortDescription(nameof(Album.Pikirler_sany), AlbumsSortDirection));
                        break;
                    case nameof(Album.Title):
                    default:
                        AlbumsView.SortDescriptions.Add(new SortDescription(nameof(Album.Title), AlbumsSortDirection));
                        break;
                }
            }
        }

        private void ApplyUsersSorting()
        {
            if (UsersView == null) return;
            using (UsersView.DeferRefresh())
            {
                UsersView.SortDescriptions.Clear();

                // Allowed sorts for users: by Name (alphabet). User requested only name.
                UsersView.SortDescriptions.Add(new SortDescription(nameof(User.Name), UsersSortDirection));
            }
        }

        // --- NEW: Toggle sort helper (keeps previous collections intact) ---
        // Toggle direction if same property, otherwise set new property with default direction
        public void ToggleSortForSongs(string property)
        {
            if (string.IsNullOrWhiteSpace(property)) return;
            if (SongsSortProperty == property)
                SongsSortDirection = SongsSortDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            else
            {
                SongsSortProperty = property;
                // sensible defaults: plays -> Desc, others -> Asc (per earlier discussion)
                SongsSortDirection = (property == nameof(Song.Tyndalymdar_sany)) ? ListSortDirection.Descending : ListSortDirection.Ascending;
            }
        }

        public void ToggleSortForArtists(string property)
        {
            if (string.IsNullOrWhiteSpace(property)) return;
            if (ArtistsSortProperty == property)
                ArtistsSortDirection = ArtistsSortDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            else
            {
                ArtistsSortProperty = property;
                ArtistsSortDirection = (property == nameof(Artist.Name)) ? ListSortDirection.Ascending : ListSortDirection.Descending;
            }
        }

        public void ToggleSortForAlbums(string property)
        {
            if (string.IsNullOrWhiteSpace(property)) return;
            if (AlbumsSortProperty == property)
                AlbumsSortDirection = AlbumsSortDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            else
            {
                AlbumsSortProperty = property;
                AlbumsSortDirection = (property == nameof(Album.Title)) ? ListSortDirection.Ascending : ListSortDirection.Descending;
            }
        }

        public void ToggleSortForUsers(string property)
        {
            if (string.IsNullOrWhiteSpace(property)) return;
            if (UsersSortProperty == property)
                UsersSortDirection = UsersSortDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            else
            {
                UsersSortProperty = property;
                UsersSortDirection = ListSortDirection.Ascending;
            }
        }

        // --- Keep previous Delete helper if needed (optional) ---
        public bool DeleteSong(Song song)
        {
            if (song == null) return false;
            try
            {
                using (var db = new SQL())
                {
                    if (db.Entry(song).State == EntityState.Detached) db.Songs.Attach(song);
                    db.Songs.Remove(song);
                    db.SaveChanges();
                }
                Songs.Remove(song);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}