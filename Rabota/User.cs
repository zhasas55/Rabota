namespace Rabota
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    public partial class User : INotifyPropertyChanged
    {
        private int _userId;
        private string _name;
        private string _country;
        private int? _favoriteSongId;
        private string _favoriteGenre;
        private string _subscriptionType;
        private Song _song;

        public int UserId
        {
            get => _userId;
            set
            {
                if (_userId == value) return;
                _userId = value;
                OnPropertyChanged(nameof(UserId));
            }
        }

        [Required]
        [StringLength(50)]
        public string Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        [StringLength(50)]
        public string Country
        {
            get => _country;
            set
            {
                if (_country == value) return;
                _country = value;
                OnPropertyChanged(nameof(Country));
            }
        }

        public int? FavoriteSongId
        {
            get => _favoriteSongId;
            set
            {
                if (_favoriteSongId == value) return;
                _favoriteSongId = value;
                OnPropertyChanged(nameof(FavoriteSongId));
            }
        }

        [StringLength(50)]
        public string favoriteGenre
        {
            get => _favoriteGenre;
            set
            {
                if (_favoriteGenre == value) return;
                _favoriteGenre = value;
                OnPropertyChanged(nameof(favoriteGenre));
            }
        }

        [Required]
        [StringLength(50)]
        public string SubscriptionType
        {
            get => _subscriptionType;
            set
            {
                if (_subscriptionType == value) return;
                _subscriptionType = value;
                OnPropertyChanged(nameof(SubscriptionType));
            }
        }

        // Навигационное свойство
        public virtual Song Song
        {
            get => _song;
            set
            {
                if (_song == value) return;
                _song = value;
                OnPropertyChanged(nameof(Song));
            }
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}