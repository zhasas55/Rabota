using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Diagnostics;

namespace Rabota
{
    public partial class SQL : DbContext
    {
        public SQL()
            : base("name=SQL")
        {
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
            Database.SetInitializer<SQL>(null);
            this.Database.Log = s => Debug.WriteLine(s);
        }

        public SQL(string connectionString)
            : base(connectionString)
        {
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
            Database.SetInitializer<SQL>(null);
            this.Database.Log = s => Debug.WriteLine(s);
        }

        public virtual DbSet<Album> Albums { get; set; }
        public virtual DbSet<Artist> Artists { get; set; }
        public virtual DbSet<Song> Songs { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Уберём правило множественного имени таблиц (оно у вас уже отключено),
            // но явно сопоставим сущности с реальными именами таблиц в БД.
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Явные соответствия сущностей -> таблицам (схема dbo)
            modelBuilder.Entity<Song>().ToTable("Songs", "dbo");
            modelBuilder.Entity<Album>().ToTable("Albums", "dbo");
            modelBuilder.Entity<Artist>().ToTable("Artists", "dbo");
            modelBuilder.Entity<User>().ToTable("Users", "dbo");

            modelBuilder.Entity<Album>()
                .HasMany(e => e.Songs)
                .WithOptional(e => e.Album)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Song>()
                .HasMany(e => e.Users)
                .WithOptional(e => e.Song)
                .HasForeignKey(e => e.FavoriteSongId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<User>()
                .Property(e => e.favoriteGenre)
                .IsUnicode(false);

            base.OnModelCreating(modelBuilder);
        }

        public void MarkAsModified<T>(T entity) where T : class
        {
            Entry(entity).State = EntityState.Modified;
        }
    }
}