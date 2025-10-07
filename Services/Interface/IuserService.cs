using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC2.Services.Interface
{
    public interface IuserService
    {
        Task<IEnumerable<Models.userList>> GetAllUsers();
    }
}
