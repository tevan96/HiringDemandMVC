using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MVC2.Services.Interface;
namespace MVC2.Controllers
{
    public class HomeController : Controller
    {
        private readonly IuserService _userService;
        public HomeController(IuserService userService)
        {
            _userService = userService;
        }
        public async Task<ActionResult>Index()
        {
            var getUserList = await _userService.GetAllUsers();
            return View();
        }
         
    }
}