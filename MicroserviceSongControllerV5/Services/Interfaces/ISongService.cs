using MicroserviceSongControllerV5.DTOs;

namespace MicroserviceSongControllerV5.Services.Interfaces;

/// <summary>
/// Application-service contract for song CRUD operations.
/// The controller depends only on this abstraction (registered with
/// <c>AddScoped&lt;ISongService, SongService&gt;()</c>), which keeps HTTP
/// concerns separate from data-access/business logic and makes the service
/// easy to mock or replace in tests.
/// All methods are asynchronous and accept a <see cref="CancellationToken"/>
/// tied to the HTTP request so aborted requests stop database work.
/// </summary>
public interface ISongService
{
    /// <summary>Returns every song ordered by ID.</summary>
    Task<IReadOnlyList<SongReadDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns a song by id, or <c>null</c> when it does not exist.</summary>
    Task<SongReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Inserts a new song and returns it with the database-generated id.</summary>
    Task<SongReadDto> CreateAsync(SongCreateDto dto, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing song; returns <c>false</c> when the id does not exist.</summary>
    Task<bool> UpdateAsync(int id, SongUpdateDto dto, CancellationToken cancellationToken = default);

    /// <summary>Deletes a song; returns <c>false</c> when the id does not exist.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
