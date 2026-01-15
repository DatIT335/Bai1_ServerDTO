using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using DTOx;
using System.Text.Json;

namespace DTO_Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hi!!!. I am a Client");
            connection();
        }

        private static void connection()
        {
            try
            {
                // Thiết lập kết nối
                Socket master = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint iEnd = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8888);
                master.Connect(iEnd);

                // Tạo dữ liệu gửi
                Car carToSend = new DTOx.Car { make = "Honda", year = 2024 };
                byte[] sendBuffer = CarToByte(carToSend);
                master.Send(sendBuffer);
                Console.WriteLine("Client sent: " + carToSend.make + " - " + carToSend.year);

                // Nhận phản hồi từ server (nếu có)
                byte[] receiveBuffer = new byte[1024];
                int received = master.Receive(receiveBuffer);
                if (received > 0)
                {
                    string response = Encoding.UTF8.GetString(receiveBuffer, 0, received);
                    Console.WriteLine("Server sent: " + response);
                }

                master.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error connect or sent : " + ex.Message);
            }
        }

        private static byte[] CarToByte(Car car)
        {
            string jsonString = JsonSerializer.Serialize(car);
            return Encoding.UTF8.GetBytes(jsonString);
        }
    }
}
