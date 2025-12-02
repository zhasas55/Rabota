namespace Rabota
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Artist : INotifyPropertyChanged
    {
        public Artist()
        {
            Albums = new HashSet<Album>();
        }

        private int _artistId;
        private string _name;
        private DateTime? _birthDate;
        private string _country;
        private long _followers;
        private long _songy_aida_tyndagandar_sany;
        private int _debuted;
        private ICollection<Album> _albums;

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

        [Column(TypeName = "date")]
        public DateTime? BirthDate
        {
            get => _birthDate;
            set
            {
                if (_birthDate == value) return;
                _birthDate = value;
                OnPropertyChanged(nameof(BirthDate));
            }
        }

        [Required]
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

        public long Followers
        {
            get => _followers;
            set
            {
                if (_followers == value) return;
                _followers = value;
                OnPropertyChanged(nameof(Followers));
            }
        }

        [Column("Songy aida tyndagandar sany")]
        public long Songy_aida_tyndagandar_sany
        {
            get => _songy_aida_tyndagandar_sany;
            set
            {
                if (_songy_aida_tyndagandar_sany == value) return;
                _songy_aida_tyndagandar_sany = value;
                OnPropertyChanged(nameof(Songy_aida_tyndagandar_sany));
            }
        }

        public int Debuted
        {
            get => _debuted;
            set
            {
                if (_debuted == value) return;
                _debuted = value;
                OnPropertyChanged(nameof(Debuted));
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Album> Albums
        {
            get => _albums;
            set
            {
                if (_albums == value) return;
                _albums = value;
                OnPropertyChanged(nameof(Albums));
            }
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}