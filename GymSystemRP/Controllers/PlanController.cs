using GymSystem.DAL.Entities;
using GymSystem.DAL.Repositories.Classes;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemRP.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepository;

        public PlanController(IPlanRepository _planRepository)
        {
            planRepository= _planRepository;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepository.GetAll();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await planRepository.GetById(id);

            if (plan == null)
                return NotFound();

            return View(plan);
        }
    }
}