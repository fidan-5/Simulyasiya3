using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_3.DAL;
using Simulation_3.Models;
using System.Threading.Tasks;

namespace Simulation_3.Controllers
{
	public class HomeController : Controller
	{
		private readonly AppDbContext _context;
		public HomeController(AppDbContext context) 
		{
				_context = context;
		} 
		public async Task<IActionResult> Index()
		{
			List<Team> team = _context.Team.ToList();
			return View(team);
		}
	}
}
