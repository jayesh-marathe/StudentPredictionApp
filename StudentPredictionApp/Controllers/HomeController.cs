using Microsoft.AspNetCore.Mvc;
using StudentPredictionApp.Data;
using StudentPredictionApp.Models;
using StudentPredictionApp.Services;

namespace StudentPredictionApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly MLService _ml;

        public HomeController(ApplicationDbContext db, MLService ml)
        {
            _db = db;
            _ml = ml;
        }

        public IActionResult Index()
        {
            return View();
        }

       
        [HttpPost]
        public IActionResult Upload(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return Content("File not selected");
                }

                var folder = Path.Combine(Directory.GetCurrentDirectory(), "Data");

               
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                var path = Path.Combine(folder, file.FileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

             
                if (!System.IO.File.Exists(path))
                {
                    return Content("File not saved!");
                }

              
                _ml.Train(path);

         
                var results = _ml.PredictAll(path);

                if (results.Count == 0)
                {
                    return Content("No data found in CSV!");
                }

                foreach (var item in results)
                {
                    double score = item.prediction;
                    string status = score < 50 ? "At Risk ⚠️" : "Safe ✅";

                    _db.Students.Add(new Student
                    {
                        StudyHours = item.data.StudyHours,
                        Attendance = item.data.Attendance,
                        PreviousScore = item.data.PreviousScore,
                        SleepHours = item.data.SleepHours,
                        PredictedScore = score,
                        Status = status
                    });
                }

                _db.SaveChanges();

                return RedirectToAction("AllResult");
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message);
            }
        }

        
        public IActionResult AllResult()
        {
            var list = _db.Students.ToList();
            return View(list);
        }

     
        public IActionResult AtRiskList()
        {
            var list = _db.Students
                .Where(x => x.PredictedScore < 50)
                .ToList();

            return View(list);
        }
    }
}