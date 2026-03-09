using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AzureDotNetFrameWorkDemo.Controllers
{
    [Authorize]
    public class PrivatePageController : Controller
    {
        // GET: PrivatePage
        public ActionResult Index()
        {
            return View();
        }
    }
}