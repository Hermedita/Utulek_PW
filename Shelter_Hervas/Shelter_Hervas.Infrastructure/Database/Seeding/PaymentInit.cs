using Shelter_Hervas.Domain.Entities;
using Shelter_Hervas.Domain.Entities.enums;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class PaymentInit
    {
        // HasData must be constant: fixed dates here, never DateTime.UtcNow.
        public IList<Payment> GetPayment1()
        {
            IList<Payment> payments = new List<Payment>();

            payments.Add(new Payment
            {
                Id = 1,
                PayMethod = "Karta",
                PayDate = new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc),
                Price = 500.00m,
                PaymentStatus = PaymentStatus.Success,
                Refund = false
            });

            payments.Add(new Payment
            {
                Id = 2,
                PayMethod = "Bankovní převod",
                PayDate = new DateTime(2026, 11, 27, 10, 0, 0, DateTimeKind.Utc),
                Price = 1000.00m,
                PaymentStatus = PaymentStatus.Success,
                Refund = false
            });

            payments.Add(new Payment
            {
                Id = 3,
                PayMethod = "Poštovní holub",
                PayDate = new DateTime(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc),
                Price = 250.00m,
                PaymentStatus = PaymentStatus.Processing,
                Refund = false
            });

            payments.Add(new Payment
            {
                Id = 4,
                PayMethod = "Karta",
                PayDate = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
                Price = 300.00m,
                PaymentStatus = PaymentStatus.Failure,
                Refund = false
            });

            return payments;
        }
    }
}
