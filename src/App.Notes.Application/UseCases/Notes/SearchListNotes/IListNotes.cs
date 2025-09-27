using App.Notes.Application.DTOs;

namespace App.Notes.Application.UseCases.Notes.SearchListNotes
{
    public interface IListNotes
    {
        Task<IReadOnlyList<NoteDto>> Execute(string? search, bool? favorite, CancellationToken ct);
    }
}
