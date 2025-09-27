using App.Notes.Domain.Interfaces;
namespace App.Notes.Infrastructure.Persistence;
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public UnitOfWork(AppDbContext db){ _db=db; }
    public Task<int> SaveChangesAsync(CancellationToken ct)=> _db.SaveChangesAsync(ct);
}
