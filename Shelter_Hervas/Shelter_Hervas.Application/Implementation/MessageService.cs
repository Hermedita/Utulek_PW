using System.Net.Mail;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class MessageService : IMessageService
{
    private readonly IContactMessageRepository _messageRepository;

    public MessageService(IContactMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async Task<bool> CreateContactMessage(string name, string email, string text)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        try
        {
            _ = new MailAddress(email.Trim());
        }
        catch (FormatException)
        {
            return false;
        }

        await _messageRepository.Add(new ContactMessage
        {
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Text = text.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        return true;
    }

    public Task<IList<ContactMessage>> GetContactMessages()
    {
        return _messageRepository.GetAll();
    }

    public Task<bool> DeleteContactMessage(int id)
    {
        return _messageRepository.Delete(id);
    }
}
