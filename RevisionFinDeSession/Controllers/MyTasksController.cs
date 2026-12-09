using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(t=> t.Project).ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create

        public IActionResult Create()
        {
            List<Project> projects = _context.Projects.ToList();
            ViewBag.liste = projects.Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name });
            return View();
        }


        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
           
            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            List<Project> projects = _context.Projects.ToList();
            ViewBag.liste = projects.Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name });
            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        public async Task<IActionResult> Complete(int id)
        {

            var tache = await _context.MyTasks.FindAsync(id);
            if(tache == null)
            {
                 return Json(new { success = false });
            }
            tache.CompletionDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                completionDate = tache.CompletionDate.Value.ToShortDateString()
            });
        }
        
        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        public async Task<IActionResult> Delete(int id)
        {
            var tache = await _context.MyTasks.FindAsync(id);
            if (tache == null)
            {
                return Json(new { success = false });
            }
            else
            {

                _context.MyTasks.Remove(tache);
              await  _context.SaveChangesAsync();
                return Json(new { success = true });
            }
        }
        
    }
}
