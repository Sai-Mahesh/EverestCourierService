using System.Collections.Generic;
using EverestCourierService.Models;

namespace EverestCourierService.Repositories
{
    public interface IOfferRepository
    {
        List<Offer> GetAllOffers();
        Offer GetOfferByCode(string code);
    }
}
