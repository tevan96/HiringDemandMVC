using MVC2.Repository;
using MVC2.Repository.Interface;
using MVC2.Services;
using MVC2.Services.Interface;
using System.Web.Mvc;
using Unity;
using Unity.Mvc5;

namespace MVC2
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();
            
            container.RegisterType<IuserRepo,userRepo>();
            container.RegisterType<IuserService, userServices>();

            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}