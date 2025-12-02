using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Todo.WebClient.Models;
using User;

namespace Todo.WebClient.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            const string target = "127.0.0.1:50051";
            Channel channel = new Channel(target, ChannelCredentials.Insecure);
            channel.ConnectAsync().ContinueWith((task) =>
            {
                if (task.Status == TaskStatus.RanToCompletion)
                {
                    Console.WriteLine("The client connected successfully");
                }
            });
            var client = new UserService.UserServiceClient(channel);
            var request = new UserIdRequest()
            {
                UserId = ""
            };
            var response = client.GetFullNameById(request);
            Console.WriteLine(response.FullName);
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
