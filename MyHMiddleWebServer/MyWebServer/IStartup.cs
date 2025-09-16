using MyHMiddleWebServer.Middlewares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyHMiddleWebServer.MyWebServer
{
    public interface IStartup
    {
        void Configure(MiddlewareBuilder builder);

    }
}
