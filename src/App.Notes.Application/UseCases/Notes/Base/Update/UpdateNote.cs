using App.Notes.Domain.Interfaces;
namespace App.Notes.Application.UseCases.Notes.Base.Update;
public class UpdateNote(
    INoteRepository noteRepository,
    IUnitOfWork unitOfWork
    ) : IUpdateNote
{
    public async Task<bool> Execute(Guid id, string title, string? content, CancellationToken ct)
    {
        try
        {
            var note = await noteRepository.GetAsync(id, ct);

            if (note is null)
            {
                return false;
            }

            note.Update(title, content);

            await unitOfWork.SaveChangesAsync(ct);

            return true;
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
