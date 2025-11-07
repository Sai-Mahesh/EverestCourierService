using System.Collections.Generic;
using System.Linq;
using EverestCourierService.Data;
using EverestCourierService.Models;
using Microsoft.EntityFrameworkCore;

namespace EverestCourierService.Repositories
{
    public class OfferRepository : IOfferRepository
    {
        private readonly CourierDbContext _context;

        public OfferRepository(CourierDbContext context)
        {
            _context = context;
        }

        public List<Offer> GetAllOffers()
        {
            return _context.Offers
                .Where(o => o.IsActive)
                .ToList();
        }

        public Offer GetOfferByCode(string code)
        {
            return _context.Offers
                .FirstOrDefault(o =>
                    o.Code.Equals(code, System.StringComparison.OrdinalIgnoreCase) &&
                    o.IsActive);
        }

        public void AddOffer(Offer offer)
        {
            _context.Offers.Add(offer);
            _context.SaveChanges();
        }

        public void UpdateOffer(Offer offer)
        {
            offer.UpdatedAt = System.DateTime.UtcNow;
            _context.Offers.Update(offer);
            _context.SaveChanges();
        }

        public void DeleteOffer(string code)
        {
            var offer = _context.Offers.Find(code);
            if (offer != null)
            {
                offer.IsActive = false;
                offer.UpdatedAt = System.DateTime.UtcNow;
                _context.SaveChanges();
            }
        }
    }
}
