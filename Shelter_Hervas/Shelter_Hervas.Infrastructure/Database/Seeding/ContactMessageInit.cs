using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class ContactMessageInit
    {
        public IList<ContactMessage> GetContactMessage1()
        {
            IList<ContactMessage> messages = new List<ContactMessage>();

            messages.Add(new ContactMessage
            {
                Id = 1,
                Text = "Dobrý den, mohl bych se přijet podívat na Mínu? Děkuji.",
                CreatedAt = new DateTime(2026, 12, 12, 9, 0, 0, DateTimeKind.Utc),
                UserId = 3
            });

            messages.Add(new ContactMessage
            {
                Id = 2,
                Text = "Chtěl bych se zeptat, jak funguje virtuální adopce koně Blesk.",
                CreatedAt = new DateTime(2026, 12, 13, 9, 0, 0, DateTimeKind.Utc),
                UserId = 3
            });

            messages.Add(new ContactMessage
            {
                Id = 3,
                Text = "Testovací zpráva od manažera pro kontrolu seznamu v administraci.",
                CreatedAt = new DateTime(2026, 12, 14, 9, 0, 0, DateTimeKind.Utc),
                UserId = 2
            });

            return messages;
        }
    }
}
