namespace App.Notes.Application.UseCases.Notes.Base.Update
{
    public interface IUpdateNote
    {
        Task<bool> Execute(Guid id, string title, string? content, CancellationToken ct);
    }
}
