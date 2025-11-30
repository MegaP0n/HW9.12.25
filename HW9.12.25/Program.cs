using System.Net;

namespace HW9._12._25
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var ip = IPAddress.Parse("127.0.0.1");

            var server = new TcpS(ip, 9000, new ConsolePresentationService());


            _ = server.StartAsync();
            Console.ReadLine();
            await server.StopAsync();
            Console.WriteLine($"Время отключения: {DateTime.Now}");
        }
        public class ConsolePresentationService : IPS
        {
            public void DisplayNotification(string message)
            {
                Console.WriteLine(message);
            }
            public void DisplayMessage(string message)
            {
                Console.WriteLine(message);
            }
            public void DisplayError(string message)
            {
                Console.WriteLine(message);
            }
        }
    }
}
