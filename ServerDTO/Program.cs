using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace DTO_server
{
    public class Program
    {
        static void Main(string[] args)
        {
            Socket listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint ipep = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8888);

            listenerSocket.Bind(ipep);
            Console.WriteLine("Server is listening!");
            int clNo = 1;

            while (true)
            {
                listenerSocket.Listen(10);
                Socket clientSocket = listenerSocket.Accept();

                // Tạo luồng xử lý client
                Thread clientThread = new Thread(() => ClientConnection(clientSocket, clNo));
                clientThread.Start();
                clNo++;
            }
        }
        private static void ClientConnection(Socket clientSocket, int clNo)
        {
            byte[] buffer = new byte[clientSocket.SendBufferSize];

            try
            {
                int received;
                do
                {
                    received = clientSocket.Receive(buffer);
                    if (received == 0) break;

                    byte[] data = new byte[received];
                    Array.Copy(buffer, data, received);

                    string json = Encoding.UTF8.GetString(data);
                    Console.WriteLine($"Client {clNo}: {json}");

                    DTOx.Car car = Newtonsoft.Json.JsonConvert.DeserializeObject<DTOx.Car>(json);
                    Console.WriteLine($"Car info: {car.make} - {car.year}");

                    // gửi phản hồi về client
                    clientSocket.Send(Encoding.UTF8.GetBytes("Received"));
                }
                while (true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Client {clNo}: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"Client {clNo} disconnect");
                clientSocket.Close();
            }
        }
        private static DTOx.Car ByteToCar(byte[] data)
        {
            string json = Encoding.UTF8.GetString(data);
            return Newtonsoft.Json.JsonConvert.DeserializeObject<DTOx.Car>(json);
        }



    }
}
