using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_3.Areas.Admin.ViewModels.Team;
using Simulation_3.DAL;
using Simulation_3.Models;
using Simulation_3.Utilities.Enums;
using Simulation_3.Utilities.Extensions;

namespace Simulation_3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin,Moderator")]
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public TeamController(AppDbContext context,IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Team> team = _context.Team.ToList();
            return View(team);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTeamVM createTeamVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (!createTeamVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "File type must be an image");
                return View();
            }
            if (createTeamVM.Photo.ValidateSize(2,FileSize.MB))
            {
                ModelState.AddModelError("Photo", "Maximum file size must be 2 MB");
                return View();
            }
            Team team = new Team()
            {
                Name = createTeamVM.Name,
                Job = createTeamVM.Job,
                ImageUrl = await createTeamVM.Photo.CreateFile(_env.WebRootPath, "assets", "img", "team")
            };
            await _context.AddRangeAsync(team);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            if(id==null || id < 1)
            {
                return BadRequest();
            }
            Team team = await _context.Team.FirstOrDefaultAsync(t=> t.Id==id);
            if (team == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View();
            }
            UpdateTeamVM updateTeamVM = new UpdateTeamVM()
            {
                Name = team.Name,
                Job = team.Job,
                Image = team.ImageUrl
            };
            return View(updateTeamVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateTeamVM updateTeamVM,int? id)
        {
            if(!ModelState.IsValid)
            {
                return View(updateTeamVM);
            }
            Team team = await _context.Team.FirstOrDefaultAsync(t=>t.Id==id);
            if(updateTeamVM.Photo is not null)
            {
                if (!updateTeamVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "File type must be an image");
                    return View();
                }
                if (updateTeamVM.Photo.ValidateSize(2, FileSize.MB))
                {
                    ModelState.AddModelError("Photo", "Maximum file size must be 2 MB");
                    return View();
                }
                team.ImageUrl = await updateTeamVM.Photo.CreateFile(_env.WebRootPath, "assets", "img", "team");

            }
            team.Name= updateTeamVM.Name;
            team.Job = updateTeamVM.Job;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Detail(int id)
        {
            Team team = _context.Team.FirstOrDefault(t=>t.Id==id);
            return View(team);
        }
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Team team = await _context.Team.FirstOrDefaultAsync(t => t.Id == id);
            if (team == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View();
            }
            team.ImageUrl.DeleteFile(_env.WebRootPath, "assets", "img", "team");
            _context.Team.Remove(team);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
