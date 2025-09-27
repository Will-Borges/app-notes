using App.Notes.Domain.Entities;
using App.Notes.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace App.Notes.Infrastructure.Persistence;
public class NoteRepository : INoteRepository
{
    private readonly AppDbContext _db;

    public NoteRepository(AppDbContext db) { _db = db; }


    public async Task AddAsync(Note note, CancellationToken ct) => await _db.Notes.AddAsync(note, ct);

    public async Task<Note?> GetAsync(Guid id, CancellationToken ct) => await _db.Notes.FindAsync(new object?[] { id }, ct);

    public async Task<IReadOnlyList<Note>> ListAsync(string? search, bool? favorite, CancellationToken ct)
    {
        var query = _db.Notes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(note => note.Title.Contains(search) || (note.Content != null && note.Content.Contains(search)));
        }

        if (favorite.HasValue) query = query.Where(n => n.Favorite == favorite.Value);

        query = query.OrderByDescending(n => n.Favorite).ThenByDescending(n => n.UpdatedAt);

        return await query.ToListAsync(ct);
    }

    public Task RemoveAsync(Note note, CancellationToken ct)
    {
        _db.Notes.Remove(note); return Task.CompletedTask;
    }
}
