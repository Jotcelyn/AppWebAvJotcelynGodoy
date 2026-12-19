using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// EF Core implementation of <see cref="ISongService"/>.
/// Registered as scoped in <c>Program.cs</c>, matching the scoped lifetime of
/// <see cref="SongDbContext"/> (one instance per HTTP request).
/// </summary>
public sealed class SongService(SongDbContext db) : ISongService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<SongReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking: read-only query, so EF Core skips change-tracker snapshots.
        // Project directly to the DTO so only the needed columns are selected.
        return await db.Songs
            .AsNoTracking()
            .OrderBy(song => song.IdSong)
            .Select(song => new SongReadDto(
                song.IdSong,
                song.SongName,
                song.SongPath,
                song.Plays))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SongReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Songs
            .AsNoTracking()
            .Where(song => song.IdSong == id)
            .Select(song => new SongReadDto(
                song.IdSong,
                song.SongName,
                song.SongPath,
                song.Plays))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SongReadDto> CreateAsync(SongCreateDto dto, CancellationToken cancellationToken = default)
    {
        var song = new Song
        {
            // Trim for clean storage; lengths were already validated by the DTO annotations.
            SongName = dto.SongName.Trim(),
            SongPath = dto.SongPath.Trim(),
            Plays = dto.Plays
        };

        db.Songs.Add(song);

        // ID_SONG is IDENTITY(1,1); EF reads the generated value back into song.IdSong.
        await db.SaveChangesAsync(cancellationToken);

        return ToReadDto(song);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, SongUpdateDto dto, CancellationToken cancellationToken = default)
    {
        // Tracked query: EF Core compares the modified properties and emits
        // an UPDATE containing only the columns that actually changed.
        var song = await db.Songs
            .FirstOrDefaultAsync(song => song.IdSong == id, cancellationToken);

        if (song is null)
        {
            return false;
        }

        song.SongName = dto.SongName.Trim();
        song.SongPath = dto.SongPath.Trim();
        song.Plays = dto.Plays;

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        // Tracked query is required because Remove() needs the entity instance.
        var song = await db.Songs
            .FirstOrDefaultAsync(song => song.IdSong == id, cancellationToken);

        if (song is null)
        {
            return false;
        }

        db.Songs.Remove(song);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static SongReadDto ToReadDto(Song song) =>
        new(song.IdSong, song.SongName, song.SongPath, song.Plays);
}
