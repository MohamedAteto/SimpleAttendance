using Attend.Models;
using Attend.Reposatories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters.Xml;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Attend.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudent repo;
        public StudentController(IStudent repo)
        {
            this.repo = repo;
        }


        public IActionResult Index()
        {
            var item = repo.GetAllStudents();
            return View(item);
        }



        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);


            repo.AddStudent(student);
            repo.Save();

            return RedirectToAction(nameof(Index));

        }



        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = repo.GetStudentById(id);

            if (item == null)
                return NotFound();

            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {



            //var item = repo.GetStudentById(student.StudentId);

            //if (item == null)
            //    return NotFound();


            //if (!ModelState.IsValid)
            //    return View(student);

            //item.Name = student.Name;
            //item.Email = student.Email;
            //repo.UpdateStudent(item);
            //return RedirectToAction(nameof(Index));




            if (!ModelState.IsValid)
                return View(student);


            repo.UpdateStudent(student);
            repo.Save();
            return RedirectToAction(nameof(Index));
        }



        [HttpGet]
        public IActionResult Delete(int id)
        {
            var item = repo.GetStudentById(id);
            if (item == null)
                return NotFound();

            return View(item);
        }
        [HttpPost , ActionName("Delete")]
        public IActionResult ConfirmDelete( int id)
        {
            var item = repo.GetStudentById(id);

            if (item == null)
                return NotFound();

            repo.DeleteStudent(id);
            repo.Save();

            return RedirectToAction(nameof(Index));
        }


        public IActionResult Details(int id)
        {
            var item = repo.GetStudentById(id);
            if (item == null)
                return NotFound();

            return View(item);
        }

    }
}
