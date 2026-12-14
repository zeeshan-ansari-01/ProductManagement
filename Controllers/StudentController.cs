using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Models;

namespace ProductManagement.Controllers
{
    public class StudentController : Controller
    {
        private static List<StudentViewModel> _students = new List<StudentViewModel>
        {
            new StudentViewModel { StudentID = 1,  StudentName = "Aarav Sharma",   ClassName = "Grade 5",  DateOfBirth = new DateTime(2015, 3, 12),  Fees = 25000m, IsActive = true  },
            new StudentViewModel { StudentID = 2,  StudentName = "Diya Patel",     ClassName = "Grade 5",  DateOfBirth = new DateTime(2015, 7, 21),  Fees = 25000m, IsActive = true  },
            new StudentViewModel { StudentID = 3,  StudentName = "Vihaan Singh",   ClassName = "Grade 6",  DateOfBirth = new DateTime(2014, 1, 9),   Fees = 27000m, IsActive = true  },
            new StudentViewModel { StudentID = 4,  StudentName = "Ananya Gupta",   ClassName = "Grade 6",  DateOfBirth = new DateTime(2014, 5, 30),  Fees = 27000m, IsActive = true  },
            new StudentViewModel { StudentID = 5,  StudentName = "Arjun Mehta",    ClassName = "Grade 7",  DateOfBirth = new DateTime(2013, 11, 4),  Fees = 29000m, IsActive = false },
            new StudentViewModel { StudentID = 6,  StudentName = "Saanvi Reddy",   ClassName = "Grade 7",  DateOfBirth = new DateTime(2013, 2, 17),  Fees = 29000m, IsActive = true  },
            new StudentViewModel { StudentID = 7,  StudentName = "Reyansh Joshi",  ClassName = "Grade 8",  DateOfBirth = new DateTime(2012, 8, 25),  Fees = 31000m, IsActive = true  },
            new StudentViewModel { StudentID = 8,  StudentName = "Myra Nair",      ClassName = "Grade 8",  DateOfBirth = new DateTime(2012, 12, 3),  Fees = 31000m, IsActive = true  },
            new StudentViewModel { StudentID = 9,  StudentName = "Kabir Khan",     ClassName = "Grade 9",  DateOfBirth = new DateTime(2011, 4, 14),  Fees = 33000m, IsActive = true  },
            new StudentViewModel { StudentID = 10, StudentName = "Ishita Verma",   ClassName = "Grade 9",  DateOfBirth = new DateTime(2011, 9, 19),  Fees = 33000m, IsActive = false },
            new StudentViewModel { StudentID = 11, StudentName = "Rohan Desai",    ClassName = "Grade 10", DateOfBirth = new DateTime(2010, 6, 8),   Fees = 35000m, IsActive = true  },
            new StudentViewModel { StudentID = 12, StudentName = "Priya Iyer",     ClassName = "Grade 10", DateOfBirth = new DateTime(2010, 10, 27), Fees = 35000m, IsActive = true  },
            new StudentViewModel { StudentID = 13, StudentName = "Aditya Kulkarni",ClassName = "Grade 5",  DateOfBirth = new DateTime(2015, 1, 15),  Fees = 25000m, IsActive = true  },
            new StudentViewModel { StudentID = 14, StudentName = "Kavya Shetty",   ClassName = "Grade 6",  DateOfBirth = new DateTime(2014, 3, 22),  Fees = 27000m, IsActive = true  },
            new StudentViewModel { StudentID = 15, StudentName = "Yash Pandey",    ClassName = "Grade 7",  DateOfBirth = new DateTime(2013, 7, 6),   Fees = 29000m, IsActive = true  },
            new StudentViewModel { StudentID = 16, StudentName = "Neha Chopra",    ClassName = "Grade 8",  DateOfBirth = new DateTime(2012, 5, 11),  Fees = 31000m, IsActive = false },
            new StudentViewModel { StudentID = 17, StudentName = "Siddharth Rao",  ClassName = "Grade 9",  DateOfBirth = new DateTime(2011, 2, 28),  Fees = 33000m, IsActive = true  },
            new StudentViewModel { StudentID = 18, StudentName = "Tanvi Bhatt",    ClassName = "Grade 10", DateOfBirth = new DateTime(2010, 12, 16), Fees = 35000m, IsActive = true  },
            new StudentViewModel { StudentID = 19, StudentName = "Manav Agarwal",  ClassName = "Grade 5",  DateOfBirth = new DateTime(2015, 9, 2),   Fees = 25000m, IsActive = true  },
            new StudentViewModel { StudentID = 20, StudentName = "Riya Malhotra",  ClassName = "Grade 6",  DateOfBirth = new DateTime(2014, 8, 13),  Fees = 27000m, IsActive = true  },
            new StudentViewModel { StudentID = 21, StudentName = "Dev Thakur",     ClassName = "Grade 7",  DateOfBirth = new DateTime(2013, 4, 24),  Fees = 29000m, IsActive = true  },
            new StudentViewModel { StudentID = 22, StudentName = "Pooja Menon",    ClassName = "Grade 8",  DateOfBirth = new DateTime(2012, 1, 7),   Fees = 31000m, IsActive = true  },
            new StudentViewModel { StudentID = 23, StudentName = "Karan Bansal",   ClassName = "Grade 9",  DateOfBirth = new DateTime(2011, 10, 31), Fees = 33000m, IsActive = false },
            new StudentViewModel { StudentID = 24, StudentName = "Aisha Siddiqui", ClassName = "Grade 10", DateOfBirth = new DateTime(2010, 3, 5),   Fees = 35000m, IsActive = true  },
            new StudentViewModel { StudentID = 25, StudentName = "Nikhil Jain",    ClassName = "Grade 10", DateOfBirth = new DateTime(2010, 7, 18),  Fees = 35000m, IsActive = true  }
        };

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Students_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(_students.ToDataSourceResult(request));
        }

        [HttpPost]
        public IActionResult Students_Create([DataSourceRequest] DataSourceRequest request, StudentViewModel student)
        {
            if (student != null && ModelState.IsValid)
            {
                student.StudentID = _students.Max(s => s.StudentID) + 1;
                _students.Add(student);
            }

            return Json(new[] { student }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public IActionResult Students_Update([DataSourceRequest] DataSourceRequest request, StudentViewModel student)
        {
            if (student != null && ModelState.IsValid)
            {
                var existing = _students.FirstOrDefault(s => s.StudentID == student.StudentID);
                if (existing != null)
                {
                    existing.StudentName = student.StudentName;
                    existing.ClassName = student.ClassName;
                    existing.DateOfBirth = student.DateOfBirth;
                    existing.Fees = student.Fees;
                    existing.IsActive = student.IsActive;
                }
            }

            return Json(new[] { student }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public IActionResult Students_Destroy([DataSourceRequest] DataSourceRequest request, StudentViewModel student)
        {
            if (student != null)
            {
                var existing = _students.FirstOrDefault(s => s.StudentID == student.StudentID);
                if (existing != null)
                {
                    _students.Remove(existing);
                }
            }

            return Json(new[] { student }.ToDataSourceResult(request, ModelState));
        }
    }
}