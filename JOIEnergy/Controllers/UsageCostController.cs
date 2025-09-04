using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JOIEnergy.Domain;
using JOIEnergy.DTO;
using JOIEnergy.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace JOIEnergy.Controllers
{
    [Route("usage")]
    public class UsageCostController : Controller
    {
        private readonly IPricePlanService _pricePlanService;
        private readonly IAccountService _accountService;

        public UsageCostController(IPricePlanService pricePlanService, IAccountService accountService)
        {
            _pricePlanService = pricePlanService;
            _accountService = accountService;
        }

        [HttpPost("getUsageCost")]
        public IActionResult GetUsageCostBySmartMeterAndPricePlan([FromBody] UsageCostDto usageCost)
        {
            try
            {
                if (string.IsNullOrEmpty(usageCost.SmartMeterId))
                    return BadRequest("Smart meter id cannot be empty");
                else if (string.IsNullOrEmpty(usageCost.PricePlanName))
                    return BadRequest("Price plan cannot be empty");
                string pricePlanId = _accountService.GetPricePlanIdForSmartMeterId(usageCost.SmartMeterId);
                Dictionary<string, decimal> costPerPricePlan = _pricePlanService.GetConsumptionCostOfElectricityReadingsForEachPricePlan(usageCost.SmartMeterId);

                return Ok(new { SmartMeterId = usageCost.SmartMeterId, PricePlan = usageCost.PricePlanName, UsageCost = 100 });
            }
            catch (System.Exception)
            {
                throw;
            }
        }
    }
}