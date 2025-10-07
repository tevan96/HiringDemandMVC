using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MVC2.Services.Interface;
namespace MVC2.Controllers
{
    public class AdministratorController : Controller
    {
        private readonly IuserService _userService;
        public AdministratorController(IuserService userService)
        {
            _userService = userService;
        }

        // GET: Administrator
        public async Task<ActionResult> UserList()
        {
            var listofUsers = await _userService.GetAllUsers();
            return View(listofUsers.ToList());
        }
    }
}