using MicroserviceSongV5.Models.Entities;

namespace MicroserviceSongV5.DTOs;

/// <summary>
/// Read model returned by the API. Keeping a DTO separate from the entity
/// prevents EF Core navigation/change-tracking details from leaking and lets
/// the JSON contract evolve independently of the database schema.
/// </summary>
/// <param name="IdSong">Database-generated identifier (ID_SONG).</param>
/// <param name="SongName">Song title (SONG_NAME).</param>
/// <param name="SongPath">Path to the audio file (SONG_PATH).</param>
/// <param name="Plays">Play counter (PLAYS), may be null.</param>
public sealed record SongResponse(
    int IdSong,
    string SongName,
    string SongPath,
    int? Plays)
{
    /// <summary>
    /// Maps a <see cref="Song"/> entity to its API representation.
    /// </summary>
    public static SongResponse FromEntity(Song song) =>
        new(song.IdSong, song.SongName, song.SongPath, song.Plays);
}
