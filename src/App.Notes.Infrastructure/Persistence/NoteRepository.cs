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

    public async Task<IReadOnlyList<Note>> SearchAll(string? search, bool? favorite, CancellationToken ct)
    {
        IQueryable<Note> query = _db.Notes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = $"%{search.Trim()}%";
            query = query.Where(q => EF.Functions.Like(q.Title, search) || (q.Content != null && EF.Functions.Like(q.Content!, search)));
        }

        if (favorite == true)
        {
            query = query.Where(n => n.Favorite);
        }

        return await query.ToListAsync();
    }

    public Task RemoveAsync(Note note, CancellationToken ct)
    {
        _db.Notes.Remove(note); return Task.CompletedTask;
    }
}
