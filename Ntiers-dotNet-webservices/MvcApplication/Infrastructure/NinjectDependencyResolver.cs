using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Ninject;
using Microsoft.AspNetCore.Mvc;


namespace MvcApplication.Infrastructure
{
public class NinjectDependencyResolver : IServiceProvider
    {
        readonly IKernel _kernel;

        public NinjectDependencyResolver(IKernel kernel)
        {
            _kernel = kernel;
        }

        public object GetService(Type serviceType)
        {
            return _kernel.TryGet(serviceType);
        }
    }
}
