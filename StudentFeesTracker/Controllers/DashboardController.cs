using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Web.Models;

namespace Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IFeeService _feeService;

        public DashboardController(IFeeService feeService)
        {
            _feeService = feeService;
        }

        public async Task<IActionResult> Index()
        {
            var totalPaid = await _feeService.GetTotalFeeCollectedAsync();
            var totalDue = await _feeService.GetTotalDueFeeAsync();
            var dues = await _feeService.GetStudentsWithDueAsync();

            var model = new DashboardViewModel
            {
                TotalCollected = totalPaid,
                TotalDue = totalDue,
                Dues = dues
            };

            return View(model);
        }

    }
}
