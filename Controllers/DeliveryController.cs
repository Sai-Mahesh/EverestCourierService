using EverestCourierService.Interfaces;
using EverestCourierService.Models;
using EverestCourierService.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EverestCourierService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryController : ControllerBase
    {
        private readonly IDeliveryCostService _costService;
        private readonly IDeliveryTimeService _timeService;

        public DeliveryController(
            IDeliveryCostService costService,
            IDeliveryTimeService timeService)
        {
            _costService = costService;
            _timeService = timeService;
        }

        /// <summary>
        /// Calculate delivery cost with offers (Problem 1)
        /// </summary>
        [HttpPost("cost")]
        public ActionResult<DeliveryResponse> CalculateDeliveryCost([FromBody] DeliveryRequest request)
        {
            if (request == null || request.Packages == null || request.Packages.Count == 0)
            {
                return BadRequest("Invalid request");
            }

            var packages = request.Packages.Select(p => new Package
            {
                Id = p.PackageId,
                Weight = p.Weight,
                Distance = p.Distance,
                OfferCode = p.OfferCode
            }).ToList();

            // Calculate cost and discount for each package
            foreach (var package in packages)
            {
                _costService.CalculateCostAndDiscount(request.BaseDeliveryCost, package);
            }

            var response = new DeliveryResponse
            {
                Results = packages.Select(p => new PackageResult
                {
                    PackageId = p.Id,
                    Discount = p.Discount,
                    TotalCost = p.TotalCost
                }).ToList()
            };

            return Ok(response);
        }

        /// <summary>
        /// Calculate delivery cost and time (Problem 2)
        /// </summary>
        [HttpPost("cost-and-time")]
        public ActionResult<DeliveryResponse> CalculateDeliveryCostAndTime([FromBody] DeliveryRequest request)
        {
            if (request == null || request.Packages == null || request.Packages.Count == 0)
            {
                return BadRequest("Invalid request");
            }

            if (!request.NumberOfVehicles.HasValue || !request.MaxSpeed.HasValue || !request.MaxCarriableWeight.HasValue)
            {
                return BadRequest("Vehicle information is required for delivery time calculation");
            }

            var packages = request.Packages.Select(p => new Package
            {
                Id = p.PackageId,
                Weight = p.Weight,
                Distance = p.Distance,
                OfferCode = p.OfferCode
            }).ToList();

            // Calculate cost and discount for each package
            foreach (var package in packages)
            {
                _costService.CalculateCostAndDiscount(request.BaseDeliveryCost, package);
            }

            // Calculate delivery times
            _timeService.CalculateDeliveryTimes(
                packages,
                request.NumberOfVehicles.Value,
                request.MaxSpeed.Value,
                request.MaxCarriableWeight.Value);

            var response = new DeliveryResponse
            {
                Results = packages.Select(p => new PackageResult
                {
                    PackageId = p.Id,
                    Discount = p.Discount,
                    TotalCost = p.TotalCost,
                    EstimatedDeliveryTime = p.EstimatedDeliveryTime
                }).ToList()
            };

            return Ok(response);
        }
    }
}
