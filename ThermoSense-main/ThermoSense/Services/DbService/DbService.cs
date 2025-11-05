using ThermoSense.Data;
using ThermoSense.Models;

namespace ThermoSense.Services.DbService;

public class DbService(SensorDbContext context) : IDbService
{
    private readonly SensorDbContext _context = context;

    public IEntityService<T> Of<T>() where T : class => new EntityService<T, SensorDbContext>(_context);

    public int SaveChange() => _context.SaveChanges();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();

}
