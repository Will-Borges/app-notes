namespace App.Notes.Application.UseCases.Notes.ToggleFavorite
{
    public interface IToggleFavorite
    {
        Task<bool> Execute(Guid id, CancellationToken ct);
    }
}
