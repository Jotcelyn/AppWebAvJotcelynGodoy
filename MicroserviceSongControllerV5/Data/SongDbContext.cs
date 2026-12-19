using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// EF Core <see cref="DbContext"/> for the existing <c>BDD_PoliMusic_Song</c> database.
/// Registered in <c>Program.cs</c> via <c>AddDbContext</c> (scoped lifetime).
/// </summary>
public class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Rows of <c>TBL_SONG</c>.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Explicit Fluent API mapping (database-first): the table already exists,
    /// so the model is configured by hand instead of by migrations/scaffolding.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            // Table + clustered primary key name exactly as in the DDL.
            entity.ToTable("TBL_SONG");
            entity.HasKey(song => song.IdSong)
                  .HasName("PK_TBL_SONG");

            // ID_SONG int IDENTITY(1,1) NOT NULL:
            // ValueGeneratedOnAdd tells EF Core that SQL Server generates the key,
            // so it is excluded from INSERT and read back via OUTPUT after saving.
            entity.Property(song => song.IdSong)
                  .HasColumnName("ID_SONG")
                  .HasColumnType("int")
                  .ValueGeneratedOnAdd();

            // SONG_NAME varchar(50) NOT NULL.
            // IsUnicode(false) + HasMaxLength(50) -> varchar(50) (NOT nvarchar).
            entity.Property(song => song.SongName)
                  .HasColumnName("SONG_NAME")
                  .HasColumnType("varchar(50)")
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .IsRequired();

            // SONG_PATH varchar(255) NOT NULL.
            entity.Property(song => song.SongPath)
                  .HasColumnName("SONG_PATH")
                  .HasColumnType("varchar(255)")
                  .HasMaxLength(255)
                  .IsUnicode(false)
                  .IsRequired();

            // PLAYS int NULL: no IsRequired() keeps the column nullable.
            entity.Property(song => song.Plays)
                  .HasColumnName("PLAYS")
                  .HasColumnType("int")
                  .IsRequired(false);
        });
    }
}
