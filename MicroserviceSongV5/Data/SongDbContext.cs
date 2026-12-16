using MicroserviceSongV5.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Data;

/// <summary>
/// EF Core context for the PoliMusic song database.
/// The context is registered in <c>Program.cs</c> with <c>AddDbContext</c>.
/// </summary>
/// <param name="options">Options supplied by dependency injection.</param>
public class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Songs stored in <c>TBL_SONG</c>.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configures the exact table/column mapping with the Fluent API so the
    /// entity matches the pre-existing SQL Server schema.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            // Physical table and clustered primary key names.
            entity.ToTable("TBL_SONG");
            entity.HasKey(song => song.IdSong)
                .HasName("PK_TBL_SONG");

            // ID_SONG is IDENTITY(1,1): ValueGeneratedOnAdd tells EF Core that
            // SQL Server generates the value, so it is omitted from INSERTs.
            entity.Property(song => song.IdSong)
                .HasColumnName("ID_SONG")
                .ValueGeneratedOnAdd();

            // SONG_NAME varchar(50) NOT NULL.
            // IsUnicode(false) maps the string to varchar instead of nvarchar.
            entity.Property(song => song.SongName)
                .HasColumnName("SONG_NAME")
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            // SONG_PATH varchar(255) NOT NULL.
            entity.Property(song => song.SongPath)
                .HasColumnName("SONG_PATH")
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsRequired();

            // PLAYS int NULL: no IsRequired() means the column is nullable.
            entity.Property(song => song.Plays)
                .HasColumnName("PLAYS");
        });
    }
}
