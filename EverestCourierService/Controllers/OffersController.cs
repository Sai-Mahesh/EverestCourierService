using Microsoft.AspNetCore.Mvc;
using EverestCourierService.Models;
using EverestCourierService.Repositories;

namespace EverestCourierService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OffersController : ControllerBase
    {
        private readonly IOfferRepository _offerRepository;

        public OffersController(IOfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        /// <summary>
        /// Get all active offers
        /// </summary>
        [HttpGet]
        public ActionResult<List<Offer>> GetAllOffers()
        {
            var offers = _offerRepository.GetAllOffers();
            return Ok(offers);
        }

        /// <summary>
        /// Get specific offer by code
        /// </summary>
        [HttpGet("{code}")]
        public ActionResult<Offer> GetOffer(string code)
        {
            var offer = _offerRepository.GetOfferByCode(code);
            if (offer == null)
            {
                return NotFound($"Offer {code} not found");
            }
            return Ok(offer);
        }

        /// <summary>
        /// Create new offer
        /// </summary>
        [HttpPost]
        public ActionResult<Offer> CreateOffer([FromBody] Offer offer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _offerRepository.AddOffer(offer);
                return CreatedAtAction(nameof(GetOffer), new { code = offer.Code }, offer);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating offer: {ex.Message}");
            }
        }

        /// <summary>
        /// Update existing offer
        /// </summary>
        [HttpPut("{code}")]
        public ActionResult UpdateOffer(string code, [FromBody] Offer offer)
        {
            if (code != offer.Code)
            {
                return BadRequest("Code mismatch");
            }

            var existing = _offerRepository.GetOfferByCode(code);
            if (existing == null)
            {
                return NotFound($"Offer {code} not found");
            }

            try
            {
                _offerRepository.UpdateOffer(offer);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating offer: {ex.Message}");
            }
        }

        /// <summary>
        /// Delete (deactivate) offer
        /// </summary>
        [HttpDelete("{code}")]
        public ActionResult DeleteOffer(string code)
        {
            var existing = _offerRepository.GetOfferByCode(code);
            if (existing == null)
            {
                return NotFound($"Offer {code} not found");
            }

            _offerRepository.DeleteOffer(code);
            return NoContent();
        }
    }
}
