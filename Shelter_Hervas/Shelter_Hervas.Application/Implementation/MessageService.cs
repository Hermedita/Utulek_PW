using System.Net.Mail;
using Shelter_Hervas.Application.Abstraction;
using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.Interfaces.Repository;

namespace Shelter_Hervas.Application.Implementation;

public class MessageService : IMessageService
{
    private const int MaxTextLength = 1000;
    private readonly IContactMessageRepository _messageRepository;

    public MessageService(IContactMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public async Task<bool> CreateContactMessage(int userId, string text, CancellationToken ct = default)
    {
        var trimmed = text?.Trim() ?? string.Empty;
        if (userId <= 0 || trimmed.Length == 0 || trimmed.Length > MaxTextLength)
        {
            return false;
        }
 
        if (!await _messageRepository.UserExistsAsync(userId, ct))
        {
            return false;
        }
 
        await _messageRepository.AddAsync(new ContactMessage
        {
            Text = trimmed,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        }, ct);
 
        await _messageRepository.SaveChangesAsync(ct);
        return true;
    }
 
    public Task<IReadOnlyList<ContactMessageDetail>> GetContactMessages(CancellationToken ct = default) =>
        _messageRepository.GetAllWithSenderAsync(ct);
 
    public async Task<bool> DeleteContactMessage(int id, CancellationToken ct = default)
    {
        var message = await _messageRepository.GetByIdAsync(id, ct);
        if (message is null)
        {
            return false;
        }
 
        _messageRepository.Remove(message);
        await _messageRepository.SaveChangesAsync(ct);
        return true;
    }
}
