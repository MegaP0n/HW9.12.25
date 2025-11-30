using System.Net.Sockets;
using System.Net;
using System.Text;

namespace Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var ip = IPAddress.Parse("127.0.0.1");
            var endPoint = new IPEndPoint(ip, 9000);

            var tcpClient = new TcpClient();
            tcpClient.Connect(endPoint);
            Console.WriteLine("Подключение к серверу выполнено");

            var stream = tcpClient.GetStream();
            int i = 0;
            while (i < 1)
            {
                var response = new List<byte>();
                int bytesRead = 10; // для считывания байтов из потока
                var message = "EURO USD\n";
                var requestBytes = Encoding.UTF8.GetBytes($"{message}\n");
                await stream.WriteAsync(requestBytes);

                while ((bytesRead = stream.ReadByte()) != '\n')
                {
                        // добавляем в буфер
                        response.Add((byte)bytesRead);
                }
                var res = Encoding.UTF8.GetString(response.ToArray());
                Console.WriteLine($"{res}");
                response.Clear();
                i++;
            }
        }
    }
}