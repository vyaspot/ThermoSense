namespace ThermoSense.Services.DbService;

public interface IDbService : IDisposable
{
    IEntityService<T> Of<T>() where T : class;
    int SaveChange();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
