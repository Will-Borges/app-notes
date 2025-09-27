namespace App.Notes.Application.UseCases.Notes.Base.Delete
{
    public interface IDeleteNote
    {
        Task<bool> Execute(Guid id, CancellationToken ct);
    }
}
