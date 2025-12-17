using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

var socketToServer = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
var ipAddress = IPAddress.Parse("127.0.0.1");
await socketToServer.ConnectAsync(ipAddress, 55555);

while (true)
{
    var responseBytes = new byte[512];
    var bytes = await socketToServer.ReceiveAsync(responseBytes);
    var response = Encoding.UTF8.GetString(responseBytes, 0, bytes);
    Console.WriteLine(response);

    Console.Write("Введите сообщение: ");
    var message = Console.ReadLine();
    var messageBytes = Encoding.UTF8.GetBytes(message);
    await socketToServer.SendAsync(messageBytes);
    
    if (message == "exit") break;
}

socketToServer.Shutdown(SocketShutdown.Both);
socketToServer.Close();