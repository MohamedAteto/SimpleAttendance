using Attend.Models;
using Attend.Reposatories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Attend.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ISubject studentRepo;
        public SubjectController(ISubject repo)
        {
            studentRepo = repo;
        }
        // GET: StudentController
        public IActionResult Index()
        {
            var students = studentRepo.GetAllSubjects();
            return View(students);
        }

        // GET: StudentController/Details/5
        public IActionResult Details(int id)
        {
            var student = studentRepo.GetSubjectById(id);
            return View(student);
        }

        // GET: StudentController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: StudentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Subject student)
        {
            if (ModelState.IsValid)
            {
                studentRepo.AddSubject(student);
                studentRepo.Save();
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // GET: StudentController/Edit/5
        public IActionResult Edit(int id)
        {
            var item = studentRepo.GetSubjectById(id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // POST: StudentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Subject student)
        {
            studentRepo.UpdateSubject(student);
            studentRepo.Save();
            return RedirectToAction("Index");
        }

        // GET: StudentController/Delete/5


        public IActionResult Delete(int id)
        {
            var item = studentRepo.GetSubjectById(id);
            if (item == null)
                return NotFound();

            return View(item);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            var item = studentRepo.GetSubjectById(id);
            if (item == null)
                return NotFound();

            studentRepo.DeleteSubject(id);
            studentRepo.Save();

            return RedirectToAction(nameof(Index));
            
        }

    }
}
