using Microsoft.AspNetCore.Mvc;
using SIST.Web.Models;
using System.Diagnostics;

namespace SIST.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Index2()
        {
            return View();
        }
        public IActionResult Index3()
        {
            return View();
        }
        public IActionResult Index4()
        {
            return View();
        }
        public IActionResult Index5()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetChatReply(string message)
        {
            message = (message ?? "").ToLower().Trim();
            string reply;

            if (string.IsNullOrWhiteSpace(message))
            {
                reply = "Please type something!";
            }
            else if (ContainsAny(message, "hi", "hello", "hey"))
            {
                reply = "Hello! How can I help you today?";
            }
            else if (ContainsAny(message, "hour", "hours", "timing", "time", "timimng", "college time", "college hours", "college hrs", "clg time", "clg hrs", "collage time", "collage hours"))
            {
                reply = "SIST operates from 9 AM to 5 PM, Monday to Friday.";
            }
            else if (ContainsAny(message, "contact", "call", "phone", "email", "cntact", "contct"))
            {
                reply = "You can reach SIST at +91-3592-295865 or email us at info@sist.edu.in.";
            }
            else if (ContainsAny(message, "location", "where", "address", "where is sist"))
            {
                reply = "Sikkim Institute of Science and Technology is located at Chisopani, South Sikkim.";
            }
            else if (ContainsAny(message, "department", "departments", "dept", "depts", "departmnt", "branch", "branches", "course", "courses", "program", "programs"))
            {
                reply = "SIST offers B.Tech programs in Computer Science & Engineering and Civil Engineering.";
            }
            else if ((ContainsAny(message, "civil", "cvl") && ContainsAny(message, "subject", "subjects", "syllabus", "topics", "subjec")))
            {
                reply = "Civil Engineering subjects include Structural Engineering, Surveying, Transportation, Geotech, etc.";
            }
            else if ((ContainsAny(message, "computer", "cse") && ContainsAny(message, "subject", "subjects", "syllabus", "topics")))
            {
                reply = "Computer Science subjects include Data Structures, DBMS, OS, Web Development, and Machine Learning.";
            }
            else if (ContainsAny(message, "fee", "fees", "payment", "cost", "pay", "fess"))
            {
                reply = "The approximate B.Tech fee at SIST is around ₹15,000 per semester. Please confirm with the office for updated info.";
            }
            else if (ContainsAny(message, "admission", "admisson", "addmission", "apply", "entrance", "jee"))
            {
                reply = "Admissions are conducted via JEE Mains and state counseling. Visit the official SIST website for updates.";
            }
            else if (ContainsAny(message, "holiday", "holidays", "off day", "leave", "weekend"))
            {
                reply = "Sundays and government-declared holidays are off. Special notices are given by the office.";
            }
            else if (ContainsAny(message, "hostel", "accommodation", "room", "stay", "hostal", "hosstel"))
            {
                reply = "Currently, SIST does not have on-campus hostel facilities. Nearby private hostels are available.";
            }
            else if (ContainsAny(message, "faculty", "facalty", "faculties", "teachers", "staff"))
            {
                reply = "SIST has experienced faculty in both Civil and Computer branches. You can check faculty profiles on the official website.";
            }
            else if (ContainsAny(message, "bye", "thank you", "thanks", "goodbye"))
            {
                reply = "Goodbye! Feel free to reach out anytime.";
            }
            else
            {
                reply = "Sorry, I didn’t understand that. Try asking about fees, subjects, departments, or contact info.";
            }

            return Json(new { reply });
        }
        private bool ContainsAny(string message, params string[] keywords)
        {
            return keywords.Any(k => message.Contains(k));
        }
        public IActionResult Index6()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult PhotoAlbum()
        {
            return View();
        }

        public IActionResult VideoAlbum()
        {
            return View();
        }

        public IActionResult PhotoGallery()
        {
            return View();
        }

        public IActionResult VideoGallery()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
