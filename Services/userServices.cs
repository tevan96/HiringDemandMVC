using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using MVC2.Repository.Interface;
using MVC2.Services.Interface;

namespace MVC2.Services
{
    public class userServices : IuserService
    {
        private readonly IuserRepo _userRepo;
        public userServices(IuserRepo userRepo)
        {
            _userRepo = userRepo;
        }
        public async Task<IEnumerable<Models.userList>> GetAllUsers()
        {
            var listofData = await Task.Run(() => _userRepo.GetAllUsers());
            return await _userRepo.GetAllUsers();
        }
    }
}