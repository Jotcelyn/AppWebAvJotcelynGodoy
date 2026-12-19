namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// EF Core entity mapped to the existing SQL Server table <c>TBL_SONG</c>.
/// Property names follow .NET conventions; the physical table/column names,
/// types, lengths and nullability are configured in
/// <see cref="Data.SongDbContext.OnModelCreating"/> via the Fluent API.
/// This type is internal to the data/service layers and is NEVER returned
/// directly from controllers — use the DTOs in <c>DTOs/</c> instead.
/// </summary>
public class Song
{
    /// <summary>
    /// Primary key, column <c>ID_SONG</c> (int IDENTITY(1,1), NOT NULL).
    /// SQL Server generates the value on INSERT.
    /// </summary>
    public int IdSong { get; set; }

    /// <summary>
    /// Column <c>SONG_NAME</c> (varchar(50), NOT NULL).
    /// </summary>
    public string SongName { get; set; } = string.Empty;

    /// <summary>
    /// Column <c>SONG_PATH</c> (varchar(255), NOT NULL).
    /// </summary>
    public string SongPath { get; set; } = string.Empty;

    /// <summary>
    /// Column <c>PLAYS</c> (int, NULL). Optional play counter.
    /// </summary>
    public int? Plays { get; set; }
}
