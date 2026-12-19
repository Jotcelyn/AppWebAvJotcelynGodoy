using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.DTOs;

/// <summary>
/// Payload for <c>PUT /api/songs/{id}</c>. Kept separate from
/// <see cref="SongCreateDto"/> so create and update contracts can evolve
/// independently (and so the update rule set can diverge later).
/// <c>ID_SONG</c> comes from the route and is never taken from the body.
/// </summary>
public sealed class SongUpdateDto
{
    /// <summary>Song title. Required, max 50 chars (SONG_NAME varchar(50)).</summary>
    /// <example>Bohemian Rhapsody (Remastered)</example>
    [Required(ErrorMessage = "SONG_NAME is required and cannot be blank.")]
    [MaxLength(50, ErrorMessage = "SONG_NAME cannot exceed 50 characters.")]
    public string SongName { get; init; } = string.Empty;

    /// <summary>Path to the audio file. Required, max 255 chars (SONG_PATH varchar(255)).</summary>
    /// <example>/music/queen/bohemian-rhapsody-remastered.mp3</example>
    [Required(ErrorMessage = "SONG_PATH is required and cannot be blank.")]
    [MaxLength(255, ErrorMessage = "SONG_PATH cannot exceed 255 characters.")]
    public string SongPath { get; init; } = string.Empty;

    /// <summary>Optional play count; must be zero or greater when supplied.</summary>
    /// <example>12</example>
    [Range(0, int.MaxValue, ErrorMessage = "PLAYS cannot be negative.")]
    public int? Plays { get; init; }
}
