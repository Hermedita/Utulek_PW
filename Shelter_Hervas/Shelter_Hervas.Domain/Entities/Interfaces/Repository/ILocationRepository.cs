namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface ILocationRepository : IRepository<Location, int>
{
    //block unsafe delete
    Task<bool> IsInUseAsync(int locationId, CancellationToken ct = default);
    //save
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    
}