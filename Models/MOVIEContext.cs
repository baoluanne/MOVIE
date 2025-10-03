using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace MOVIE.Models
{
    public partial class MOVIEContext : DbContext
    {
        public MOVIEContext()
        {
        }

        public MOVIEContext(DbContextOptions<MOVIEContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Account> Accounts { get; set; }
        public virtual DbSet<Actor> Actors { get; set; }
        public virtual DbSet<ActorMovie> ActorMovies { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<CategoryMovie> CategoryMovies { get; set; }
        public virtual DbSet<Comment> Comments { get; set; }
        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<CountryMovie> CountryMovies { get; set; }
        public virtual DbSet<Director> Directors { get; set; }
        public virtual DbSet<DirectorMovie> DirectorMovies { get; set; }
        public virtual DbSet<Movie> Movies { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=(local);uid=sa;pwd=123;database=MOVIE");

            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(e => e.Username)
                    .HasName("PK__Account__536C85E5ED0187FE");

                entity.ToTable("Account");

                entity.Property(e => e.Username).HasMaxLength(255);

                entity.Property(e => e.AccountName).HasMaxLength(255);

                entity.Property(e => e.Address).HasMaxLength(255);

                entity.Property(e => e.Avartar).HasMaxLength(255);

                entity.Property(e => e.Email).HasMaxLength(255);

                entity.Property(e => e.Password).HasMaxLength(255);

                entity.Property(e => e.Phone).HasMaxLength(255);

                entity.Property(e => e.Role).HasMaxLength(255);
            });

            modelBuilder.Entity<Actor>(entity =>
            {
                entity.HasKey(e => e.Idactor)
                    .HasName("PK__Actor__7E8334FE00CCE66D");

                entity.ToTable("Actor");

                entity.Property(e => e.Idactor).HasMaxLength(255);

                entity.Property(e => e.InfoActor).HasMaxLength(255);

                entity.Property(e => e.NameActor).HasMaxLength(255);

                entity.Property(e => e.PicActor).HasMaxLength(255);
            });

            modelBuilder.Entity<ActorMovie>(entity =>
            {
                entity.HasKey(e => new { e.Idmovie, e.Idactor })
                    .HasName("PK__ActorMov__C2A1A55A01D91AE9");

                entity.ToTable("ActorMovie");

                entity.Property(e => e.Idmovie).HasMaxLength(255);

                entity.Property(e => e.Idactor).HasMaxLength(255);

                entity.HasOne(d => d.IdactorNavigation)
                    .WithMany(p => p.ActorMovies)
                    .HasForeignKey(d => d.Idactor)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__ActorMovi__Idact__66603565");

                entity.HasOne(d => d.IdmovieNavigation)
                    .WithMany(p => p.ActorMovies)
                    .HasForeignKey(d => d.Idmovie)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__ActorMovi__Idmov__6754599E");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Idcategory)
                    .HasName("PK__Category__113A1A81B81EBE71");

                entity.ToTable("Category");

                entity.Property(e => e.Idcategory).HasMaxLength(255);

                entity.Property(e => e.NameCategory).HasMaxLength(255);

                entity.Property(e => e.PicCategory).HasMaxLength(255);
            });

            modelBuilder.Entity<CategoryMovie>(entity =>
            {
                entity.HasKey(e => new { e.Idmovie, e.Idcategory })
                    .HasName("PK__Category__345A37BD65944D90");

                entity.ToTable("CategoryMovie");

                entity.Property(e => e.Idmovie).HasMaxLength(255);

                entity.Property(e => e.Idcategory).HasMaxLength(255);

                entity.HasOne(d => d.IdcategoryNavigation)
                    .WithMany(p => p.CategoryMovies)
                    .HasForeignKey(d => d.Idcategory)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__CategoryM__Idcat__6E01572D");

                entity.HasOne(d => d.IdmovieNavigation)
                    .WithMany(p => p.CategoryMovies)
                    .HasForeignKey(d => d.Idmovie)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__CategoryM__Idmov__6EF57B66");
            });

            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.IdComment)
                    .HasName("PK__Comment__57C9AD58CBB58779");

                entity.ToTable("Comment");

                entity.Property(e => e.IdComment).HasMaxLength(255);

                entity.Property(e => e.Comment1)
                    .HasMaxLength(255)
                    .HasColumnName("Comment");

                entity.Property(e => e.DateComment).HasColumnType("datetime");

                entity.Property(e => e.Idmovie).HasMaxLength(255);

                entity.Property(e => e.Username).HasMaxLength(255);

                entity.HasOne(d => d.IdmovieNavigation)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.Idmovie)
                    .HasConstraintName("FK__Comment__Idmovie__6383C8BA");

                entity.HasOne(d => d.UsernameNavigation)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.Username)
                    .HasConstraintName("FK__Comment__Usernam__628FA481");
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.HasKey(e => e.Idcountry)
                    .HasName("PK__Country__66E301FBC17036B3");

                entity.ToTable("Country");

                entity.Property(e => e.Idcountry).HasMaxLength(255);

                entity.Property(e => e.NameCountry).HasMaxLength(255);
            });

            modelBuilder.Entity<CountryMovie>(entity =>
            {
                entity.HasKey(e => new { e.Idmovie, e.Idcountry })
                    .HasName("PK__CountryM__9327A60A4FBBDD9C");

                entity.ToTable("CountryMovie");

                entity.Property(e => e.Idmovie).HasMaxLength(255);

                entity.Property(e => e.Idcountry).HasMaxLength(255);

                entity.HasOne(d => d.IdcountryNavigation)
                    .WithMany(p => p.CountryMovies)
                    .HasForeignKey(d => d.Idcountry)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__CountryMo__Idcou__71D1E811");

                entity.HasOne(d => d.IdmovieNavigation)
                    .WithMany(p => p.CountryMovies)
                    .HasForeignKey(d => d.Idmovie)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__CountryMo__Idmov__72C60C4A");
            });

            modelBuilder.Entity<Director>(entity =>
            {
                entity.HasKey(e => e.Iddirec)
                    .HasName("PK__Director__11A8491E61678250");

                entity.ToTable("Director");

                entity.Property(e => e.Iddirec).HasMaxLength(255);

                entity.Property(e => e.InfoDirec).HasMaxLength(255);

                entity.Property(e => e.NameDirec).HasMaxLength(255);

                entity.Property(e => e.PicDirec).HasMaxLength(255);
            });

            modelBuilder.Entity<DirectorMovie>(entity =>
            {
                entity.HasKey(e => new { e.Idmovie, e.Iddirec })
                    .HasName("PK__Director__C4531284D4B776AD");

                entity.ToTable("DirectorMovie");

                entity.Property(e => e.Idmovie).HasMaxLength(255);

                entity.Property(e => e.Iddirec).HasMaxLength(255);

                entity.HasOne(d => d.IddirecNavigation)
                    .WithMany(p => p.DirectorMovies)
                    .HasForeignKey(d => d.Iddirec)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DirectorM__Iddir__6A30C649");

                entity.HasOne(d => d.IdmovieNavigation)
                    .WithMany(p => p.DirectorMovies)
                    .HasForeignKey(d => d.Idmovie)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DirectorM__Idmov__6B24EA82");
            });

            modelBuilder.Entity<Movie>(entity =>
            {
                entity.HasKey(e => e.Idmovie)
                    .HasName("PK__Movie__35499615A67EBD5D");

                entity.ToTable("Movie");

                entity.Property(e => e.Idmovie).HasMaxLength(255);

                entity.Property(e => e.Api)
                    .HasMaxLength(255)
                    .HasColumnName("API");

                entity.Property(e => e.DateUpload).HasColumnType("datetime");

                entity.Property(e => e.InfoMovie).HasMaxLength(255);

                entity.Property(e => e.NameMovie).HasMaxLength(255);

                entity.Property(e => e.PicMovie).HasMaxLength(255);

                entity.Property(e => e.Watch).HasColumnName("watch");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
