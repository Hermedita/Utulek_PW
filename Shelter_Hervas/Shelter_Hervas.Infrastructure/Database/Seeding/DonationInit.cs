using Shelter_Hervas.Domain.Entities;

namespace Shelter_Hervas.Infrastructure.Database.Seeding
{
    internal class DonationInit
    {
        public IList<Donation> GetDonation1()
        {
            IList<Donation> donations = new List<Donation>();

            donations.Add(new Donation
            {
                Id = 1,
                UserId = 1, // Admin
                PaymentId = 1
            });

            donations.Add(new Donation
            {
                Id = 2,
                UserId = 3, // Jan Novák
                PaymentId = 2
            });

            return donations;
        }
    }
}
