using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.Identity;
using MVC2.Models;
using MVC2.Repository.Interface;
namespace MVC2.Repository
{
    public class userRepo : IuserRepo
    {
        private readonly HiringDemandDDBEntities _dbContext;

        public userRepo(HiringDemandDDBEntities dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<userList>> GetAllUsers()
        {

            return  await _dbContext.userLists.ToListAsync();
        }
    }
}