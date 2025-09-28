using App.Notes.Domain.Entities;
namespace App.Notes.Domain.Interfaces;
public interface INoteRepository
{
    Task<Note?> GetAsync(Guid id, CancellationToken ct);
    Task AddAsync(Note note, CancellationToken ct);
    Task RemoveAsync(Note note, CancellationToken ct);
    Task<IReadOnlyList<Note>> SearchAll(string? search, bool? favorite, CancellationToken ct);
}
