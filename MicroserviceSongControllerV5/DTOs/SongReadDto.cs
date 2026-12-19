namespace MicroserviceSongControllerV5.DTOs;

/// <summary>
/// Outbound representation of a song. Keeping a dedicated DTO (instead of
/// exposing the EF entity) decouples the public JSON contract from the
/// database schema and prevents EF tracking/navigation details from leaking.
/// </summary>
/// <param name="IdSong">Database-generated identifier (ID_SONG).</param>
/// <param name="SongName">Song title (SONG_NAME).</param>
/// <param name="SongPath">Location of the audio file (SONG_PATH).</param>
/// <param name="Plays">Optional play counter (PLAYS).</param>
public sealed record SongReadDto(
    int IdSong,
    string SongName,
    string SongPath,
    int? Plays);
