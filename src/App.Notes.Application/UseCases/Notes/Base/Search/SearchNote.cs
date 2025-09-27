using App.Notes.Application.DTOs;
using App.Notes.Domain.Interfaces;
namespace App.Notes.Application.UseCases.Notes.Base.Search;
public class SearchNote(
    INoteRepository noteRepository
    ) : ISearchNote
{
    public async Task<NoteDto?> Execute(Guid id, CancellationToken ct)
    {
        try
        {
            var note = await noteRepository.GetAsync(id, ct);
            return note is null ? null : new NoteDto(note.Id, note.Title, note.Content, note.Favorite, note.UpdatedAt);
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
