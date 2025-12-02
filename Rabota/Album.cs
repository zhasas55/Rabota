namespace Rabota
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Album : INotifyPropertyChanged
    {
        public Album()
        {
            Songs = new HashSet<Song>();
        }

        private int _albumId;
        private int _artistId;
        private string _title;
        private DateTime _released;
        private long _totalTracks;
        private string _label;
        private int? _pikirler_sany;
        private Artist _artist;
        private ICollection<Song> _songs;

        public int AlbumId
        {
            get => _albumId;
            set
            {
                if (_albumId == value) return;
                _albumId = value;
                OnPropertyChanged(nameof(AlbumId));
            }
        }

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
            }
        }

        [Column(TypeName = "date")]
        public DateTime Released
        {
            get => _released;
            set
            {
                if (_released == value) return;
                _released = value;
                OnPropertyChanged(nameof(Released));
            }
        }

        public long totalTracks
        {
            get => _totalTracks;
            set
            {
                if (_totalTracks == value) return;
                _totalTracks = value;
                OnPropertyChanged(nameof(totalTracks));
            }
        }

        [StringLength(50)]
        public string Label
        {
            get => _label;
            set
            {
                if (_label == value) return;
                _label = value;
                OnPropertyChanged(nameof(Label));
            }
        }

        [Column("Pikirler sany")]
        public int? Pikirler_sany
        {
            get => _pikirler_sany;
            set
            {
                if (_pikirler_sany == value) return;
                _pikirler_sany = value;
                OnPropertyChanged(nameof(Pikirler_sany));
            }
        }

        public virtual Artist Artist
        {
            get => _artist;
            set
            {
                if (_artist == value) return;
                _artist = value;
                OnPropertyChanged(nameof(Artist));
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Song> Songs
        {
            get => _songs;
            set
            {
                if (_songs == value) return;
                _songs = value;
                OnPropertyChanged(nameof(Songs));
            }
        }

        // INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}