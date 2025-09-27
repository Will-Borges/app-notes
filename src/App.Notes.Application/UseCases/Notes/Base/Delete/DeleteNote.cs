using App.Notes.Domain.Interfaces;
namespace App.Notes.Application.UseCases.Notes.Base.Delete;
public class DeleteNote(
    INoteRepository noteRepository,
    IUnitOfWork unitOfWork
    ) : IDeleteNote
{
    public async Task<bool> Execute(Guid id, CancellationToken ct)
    {
        try
        {
            var note = await noteRepository.GetAsync(id, ct);
            if (note is null)
            {
                return false;
            }

            await noteRepository.RemoveAsync(note, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return true;
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
        
    }
}
