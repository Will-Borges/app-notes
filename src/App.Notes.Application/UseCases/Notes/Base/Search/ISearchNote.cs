using App.Notes.Application.DTOs;

namespace App.Notes.Application.UseCases.Notes.Base.Search
{
    public interface ISearchNote
    {
        Task<NoteDto?> Execute(Guid id, CancellationToken ct);
    }
}
