using App.Notes.Domain.Interfaces;
namespace App.Notes.Application.UseCases.Notes.ToggleFavorite;
public class ToggleFavorite(
    INoteRepository noteRepository,
    IUnitOfWork unitOfWork
    ) : IToggleFavorite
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

            note.ToggleFavorite();

            await unitOfWork.SaveChangesAsync(ct);
            return true;
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }
}
