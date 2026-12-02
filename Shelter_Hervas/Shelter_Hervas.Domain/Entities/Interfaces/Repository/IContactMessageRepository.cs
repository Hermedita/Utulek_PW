using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Domain.Entities.Interfaces.Repository;

public interface IContactMessageRepository
{
    Task Add(ContactMessage message);
    Task<IList<ContactMessage>> GetAll();
    Task<bool> Delete(int id);
}
