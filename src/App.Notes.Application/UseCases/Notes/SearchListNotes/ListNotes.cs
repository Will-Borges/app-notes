using App.Notes.Application.DTOs;
using App.Notes.Domain.Interfaces;
namespace App.Notes.Application.UseCases.Notes.SearchListNotes;
public class ListNotes(
    INoteRepository noteRepository
    ) : IListNotes
{
    public async Task<IReadOnlyList<NoteDto>> Execute(string? search, bool? favorite, CancellationToken ct)
    {
        var list = await noteRepository.SearchAll(search, favorite, ct);

        return list.Select(n => new NoteDto(n.Id, n.Title, n.Content, n.Favorite, n.UpdatedAt)).ToList();
    }
}
