using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Application.Abstraction;

public interface IMessageService
{
    Task<bool> CreateContactMessage(string name, string email, string text);
    Task<IList<ContactMessage>> GetContactMessages();
    Task<bool> DeleteContactMessage(int id);
}
