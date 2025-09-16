using MyHMiddleWebServer.MyWebServer;

namespace MyHMiddleWebServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WebHost host = new(27001);
            host.UseStartup<Startup>();
            host.Run();
        }
    }
}