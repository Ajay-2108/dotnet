using DemoProject.Model;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Runtime.InteropServices;

namespace DemoProject.Controllers
{
    public class HomeController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        [HttpGet("/threedemo")]
        public JsonResult ajay()
        {
            List<Users> a = new List<Users>();
            Myaddress address = new Myaddress { street = "south street", suite = "apt-523", city = "cbe", zipcode = "624355" };
            Myaddress address2 = new Myaddress { street = "west street", suite = "apt-520", city = "odc", zipcode = "624614" };
            Company name = new Company { name = "Romaguera-Crona", catchPhrase = "Multi-layered client-server neural-net", bs = "harness real-time e-markets" };
            Company name2 = new Company { name = "Deckow-Crist", catchPhrase = "Proactive didactic contingency", bs = "synergize scalable supply-chains" };

            a.Add(new Users { id = 1, name = "vijay", username = "kumar", email = "vijay75@gmail.com", myaddress = address, phone = 949855884, website = "google.com", company = name2 });
            a.Add(new Users { id = 2, name = "ajay", username = "krishna", email = "lajaykrish@gmail.com", myaddress = address2, phone = 958256959, website = "email.com", company = name });

            return Json(a);
        }
    }
}
