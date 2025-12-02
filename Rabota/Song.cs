using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rabota
{
    public partial class Song : INotifyPropertyChanged
    {
        public Song()
        {
            Users = new HashSet<User>();
        }

        private int _songId;
        private int _artistId;
        private int? _albumId;
        private string _title;
        private string _produced;
        private string _genre;
        private TimeSpan _duration;
        private long? _tyndalymdar_sany;
        private Album _album;
        private Artist _artist;
        private ICollection<User> _users;

        [Key]
        public int SongId
        {
            get => _songId;
            set
            {
                if (_songId == value) return;
                _songId = value;
                OnPropertyChanged(nameof(SongId));
            }
        }

        [Required]
        public int ArtistId
        {
            get => _artistId;
            set
            {
                if (_artistId == value) return;
                _artistId = value;
                OnPropertyChanged(nameof(ArtistId));
            }
        }

        public int? AlbumId
        {
            get => _albumId;
            set
            {
                if (_albumId == value) return;
                _albumId = value;
                OnPropertyChanged(nameof(AlbumId));
            }
        }

        [Required]
        [StringLength(50)]
        public string Title
        {
            get => _title;
            set
            {
                if (_title == value) return;
                _title = value;
                OnPropertyChanged(nameof(Title));
                OnPropertyChanged(nameof(DisplayName)); // обновляем отображаемое имя
            }
        }

        // Продюсер. В базе хранится как строка, но для отображения можно преобразовать в год
        [StringLength(50)]
        public string Produced
        {
            get => _produced;
            set
            {
                if (_produced == value) return;
                _produced = value;
                OnPropertyChanged(nameof(Produced));
                OnPropertyChanged(nameof(ProducedYear));
            }
        }

        [Required]
        [StringLength(50)]
        public string genre
        {
            get => _genre;
            set
            {
                if (_genre == value) return;
                _genre = value;
                OnPropertyChanged(nameof(genre));
            }
        }

        [Required]
        public TimeSpan Duration
        {
            get => _duration;
            set
            {
                if (_duration == value) return;
                _duration = value;
                OnPropertyChanged(nameof(Duration));
            }
        }

        // Колонка базы данных с другим именем
        [Column("Tyndalymdar sany")]
        public long? Tyndalymdar_sany
        {
            get => _tyndalymdar_sany;
            set
            {
                if (_tyndalymdar_sany == value) return;
                _tyndalymdar_sany = value;
                OnPropertyChanged(nameof(Tyndalymdar_sany));
            }
        }

        // Навигационные свойства
        public virtual Album Album
        {
            get => _album;
            set
            {
                if (_album == value) return;
                _album = value;
                OnPropertyChanged(nameof(Album));
                OnPropertyChanged(nameof(DisplayName)); // album change can affect display if needed
            }
        }

        public virtual Artist Artist
        {
            get => _artist;
            set
            {
                if (_artist == value) return;
                // unsubscribe from previous artist PropertyChanged if needed (optional)
                if (_artist is INotifyPropertyChanged oldNotify)
                    oldNotify.PropertyChanged -= Artist_PropertyChanged;

                _artist = value;

                // subscribe to new artist PropertyChanged so DisplayName updates when artist.Name changes
                if (_artist is INotifyPropertyChanged newNotify)
                    newNotify.PropertyChanged += Artist_PropertyChanged;

                OnPropertyChanged(nameof(Artist));
                OnPropertyChanged(nameof(DisplayName)); // обновляем отображаемое имя
            }
        }

        private void Artist_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // если у артиста меняется имя — обновляем DisplayName
            if (e.PropertyName == nameof(Artist.Name) || string.IsNullOrEmpty(e.PropertyName))
                OnPropertyChanged(nameof(DisplayName));
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<User> Users
        {
            get => _users;
            set
            {
                if (_users == value) return;
                _users = value;
                OnPropertyChanged(nameof(Users));
            }
        }

        // Удобное свойство только для отображения — не сохраняется в базу
        [NotMapped]
        public int? ProducedYear
        {
            get
            {
                if (int.TryParse(Produced, out int year))
                    return year;
                return null;
            }
        }

        // Новое свойство для отображения "Орындаушы — Атауы"
        [NotMapped]
        public string DisplayName
        {
            get
            {
                var artistName = Artist?.Name;
                if (!string.IsNullOrWhiteSpace(artistName))
                    return $"{artistName} — {Title}";
                return Title ?? string.Empty;
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}