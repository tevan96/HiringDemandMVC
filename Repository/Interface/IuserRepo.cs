using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC2.Repository.Interface
{
    public interface IuserRepo
    {
        Task<IEnumerable<Models.userList>> GetAllUsers();
    }
}
