using Microsoft.AspNetCore.Mvc;
using Petrica_Alexandru_Lab5.Models;
using Petrica_Alexandru_Lab5.Services;
using System.Threading.Tasks;

namespace Nume_Prenume_Lab5.Controllers
{
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;

        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new RiskPredictionViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var input = new RiskInput
            {
                inspectionType = model.InspectionType,
                violationDescription = model.ViolationDescription
            };

            var prediction = await _riskService.PredictRiskAsync(input);
            model.PredictedRisk = prediction;

            return View(model);
        }
    }
}