using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HW9._12._25
{
    public class TcpS
    {
        private IPEndPoint _endPoint;
        private TcpListener _listener;
        private bool _isRunning = false;
        private CancellationTokenSource _cts = new CancellationTokenSource();
        private IPS _presentationServis;

        public TcpS(IPAddress ipAdress, int port, IPS presentationService)
        {
            _endPoint = new IPEndPoint(ipAdress, port);
            _listener = new TcpListener(_endPoint);

            _presentationServis = presentationService;
        }

        public async Task StartAsync()
        {
            if (_isRunning) return;
            _isRunning = true;

            _presentationServis.DisplayNotification("Сервер запущен");
            await ListenAsync(_cts.Token);
        }

        public Task StopAsync()
        {
            if (!_isRunning) return Task.CompletedTask;
            _isRunning = false;

            _cts.Cancel();
            _listener.Stop();
            return Task.CompletedTask;
        }

        private async Task ListenAsync(CancellationToken cancellationToken)
        {
            _listener.Start();
            _presentationServis.DisplayNotification($"Сервер ожидание входящие подключения на порту {_endPoint.Port}");
            while (!cancellationToken.IsCancellationRequested)
            {
                var tcpClient = await _listener.AcceptTcpClientAsync(cancellationToken);
                _presentationServis.DisplayNotification($"Входящее подключение {tcpClient.Client.RemoteEndPoint.ToString()}");
                // Проверка на текущее кол-во подключений
                _ = ClientHandlerAsync(tcpClient, cancellationToken);
            }
        }

        public string GetCours(string Choise)
        {
            switch(Choise)
            {
                case "EURO USD\n":
                    return "1 евро стоит 1.16 доллара";
                case "USD EURO\n":
                    return "1 доллар стоит 0.8621 евро";
                    
            }
            return "Неверно выбраны валюты";
        }

        private async Task ClientHandlerAsync(TcpClient tcpClient, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Время подключения: {DateTime.Now}");
            var stream = tcpClient.GetStream();
            var buffer = new List<byte>();
            var readByte = 0;
            do
            {
                readByte = stream.ReadByte();
                buffer.Add((byte)readByte);
            } while (readByte != '\n');

            var request = Encoding.UTF8.GetString(buffer.ToArray());
            //_presentationServis.DisplayMessage(request);
            Console.WriteLine(request);
            //await Task.Delay(6000);
            var response = $"{GetCours(request)}\n";
            var responseBytes = Encoding.UTF8.GetBytes(response);
            await stream.WriteAsync(responseBytes);
            await Task.Delay(5000);
            stream.Close();
            tcpClient.Close();
        }
    }
}
