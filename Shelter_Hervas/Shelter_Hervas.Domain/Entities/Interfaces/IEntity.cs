using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Domain.Entities.Interfaces;

public interface IEntity<TKey> where TKey : notnull
{
    TKey Id { get; set; }
}