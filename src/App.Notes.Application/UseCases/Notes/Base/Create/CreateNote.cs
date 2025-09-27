using App.Notes.Domain.Entities;
using App.Notes.Domain.Interfaces;
namespace App.Notes.Application.UseCases.Notes.Base.Create;
public class CreateNote(
    INoteRepository noteRepository,
    IUnitOfWork unitOfWork
    ) : ICreateNote
{
    public async Task<Guid> Execute(string title, string? content, CancellationToken ct)
    {
        try
        {
            var note = new Note(title, content);
            await noteRepository.AddAsync(note, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return note.Id;
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
