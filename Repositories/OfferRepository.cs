using System.Collections.Generic;
using System.Linq;
using EverestCourierService.Models;

namespace EverestCourierService.Repositories
{
    public class OfferRepository : IOfferRepository
    {
        private readonly List<Offer> _offers;

        public OfferRepository()
        {
            // Initialize with the offers from the problem statement
            _offers = new List<Offer>
            {
                new Offer
                {
                    Code = "OFR001",
                    DiscountPercentage = 10,
                    MinWeight = 70,
                    MaxWeight = 200,
                    MinDistance = 0,
                    MaxDistance = 200
                },
                new Offer
                {
                    Code = "OFR002",
                    DiscountPercentage = 7,
                    MinWeight = 100,
                    MaxWeight = 250,
                    MinDistance = 50,
                    MaxDistance = 150
                },
                new Offer
                {
                    Code = "OFR003",
                    DiscountPercentage = 5,
                    MinWeight = 10,
                    MaxWeight = 150,
                    MinDistance = 50,
                    MaxDistance = 250
                }
            };
        }

        public List<Offer> GetAllOffers()
        {
            return _offers;
        }

        public Offer GetOfferByCode(string code)
        {
            return _offers.FirstOrDefault(o =>
                o.Code.Equals(code, System.StringComparison.OrdinalIgnoreCase));
        }
    }
}
