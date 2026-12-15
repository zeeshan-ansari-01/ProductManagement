using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Models;
using ProductManagement.Repositories;

namespace ProductManagement.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }
        
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Students_Read([DataSourceRequest] DataSourceRequest request)
        {
            var students = await _studentRepository.GetAllStudentsAsync();

            return Json(students.ToDataSourceResult(request));
        }

        [HttpPost]
        public async Task<IActionResult> Students_Create([DataSourceRequest] DataSourceRequest request, StudentViewModel student)
        {
            if (student != null && ModelState.IsValid)
            {
                await _studentRepository.CreateStudentAsync(student);
            }

            return Json(new[] { student }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public async Task<IActionResult> Students_Update([DataSourceRequest] DataSourceRequest request, StudentViewModel student)
        {
            if (student != null && ModelState.IsValid)
            {
                await _studentRepository.UpdateStudentAsync(student);
            }

            return Json(new[] { student }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public async Task<IActionResult> Students_Destroy([DataSourceRequest] DataSourceRequest request, StudentViewModel student)
        {
            if (student != null)
            {
                await _studentRepository.DeleteStudentAsync(student.StudentID);
            }

            return Json(new[] { student }.ToDataSourceResult(request, ModelState));
        }
    }
}