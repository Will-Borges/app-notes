namespace App.Notes.Application.UseCases.Notes.Base.Create
{
    public interface ICreateNote
    {
        Task<Guid> Execute(string title, string? content, CancellationToken ct);
    }
}
