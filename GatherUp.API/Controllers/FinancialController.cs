using GatherUp.API.Models;
using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinancialController : ControllerBase
    {
        private readonly IBudgetService _budgetService;
        private readonly IPersonService _personService;

        public FinancialController(IBudgetService budgetService, IPersonService personService)
        {
            _budgetService = budgetService;
            _personService = personService;
        }

        [HttpGet("event/{eventId}/summary")]
        public IActionResult GetSummary(int eventId)
        {
            return Ok(new
            {
                totalCollected = _budgetService.GetTotalCollected(eventId),
                totalOwed = _budgetService.GetTotalOwed(eventId),
                balance = _budgetService.GetCurrentBalance(eventId)
            });
        }

        [HttpGet("event/{eventId}/vendors")]
        public IActionResult GetVendors(int eventId)
        {
            return Ok(_budgetService.GetAllVendors(eventId));
        }

        [HttpGet("event/{eventId}/vendors/debt")]
        public IActionResult GetVendorsWithDebt(int eventId)
        {
            return Ok(_budgetService.GetVendorsWithDebt(eventId));
        }

        [HttpPost("event/{eventId}/vendors")]
        public IActionResult AddVendor(int eventId, [FromBody] AddVendorRequest request, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, eventId))
                return StatusCode(403, new { message = "Only event manager can add vendors" });

            var vendor = new VendorAllocation
            {
                Name = request.Name,
                AmountOwed = request.AmountOwed
            };

            _budgetService.AddVendor(eventId, vendor);
            return Ok(vendor);
        }

        [HttpPost("event/{eventId}/vendors/{vendorId}/receipts")]
        public IActionResult AddReceipt(int eventId, int vendorId, [FromBody] AddReceiptRequest request, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, eventId))
                return StatusCode(403, new { message = "Only event manager can add receipts" });

            var receipt = new ReceiptDetails(request.ReceiptNumber, request.Amount, request.Date);
            _budgetService.AddReceipt(eventId, vendorId, receipt);
            return Ok(receipt);
        }
    }
}
