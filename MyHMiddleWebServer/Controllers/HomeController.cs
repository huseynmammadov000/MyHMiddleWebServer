using MyHMiddleWebServer.ActionResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MyHMiddleWebServer.Controllers
{
    public  class HomeController : Controller
    {
        public IActionResult Index()
        {
            return (IActionResult)View();
        }

        public IActionResult About()
        {
            return (IActionResult)View();
        }
    }
}
