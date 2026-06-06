
using GymSystemDemo.DAL.Context;
using GymSystemDemo.DAL.Repositorys.Classes;
using GymSystemDemo.DAL.Repositorys.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystemDemo.Controllers
{
    public class PlanController:Controller
    {
        private readonly IPlanRepositorty _planRepositorty;
        public PlanController(IPlanRepositorty planRepositorty)//planRepositorty is pramter
        {
            _planRepositorty = planRepositorty;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plan = await _planRepositorty.GetAllAsync(ct :ct);
            return View(plan);  //view with model 

        }

        public async Task<IActionResult> Details(int id ,CancellationToken ct)
        {
            var plan = await _planRepositorty.GetByIdAsync(id,ct);
            if (plan == null)
                RedirectToAction(nameof(Index));
            return View(plan);
        }
    }

   
}
