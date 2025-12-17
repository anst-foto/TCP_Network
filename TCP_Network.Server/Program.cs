using System.Net;
using System.Net.Sockets;
using System.Text;

var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
var ipEndPoint = new IPEndPoint(IPAddress.Any, 55555);
socket.Bind(ipEndPoint);
socket.Listen(10);

var socketToClient = await socket.AcceptAsync();
var message = "Hello, World!";
var messageBytes = Encoding.UTF8.GetBytes(message);
await socketToClient.SendAsync(messageBytes);

while (true)
{
    var responseBytes = new byte[512];
    var bytes = await socketToClient.ReceiveAsync(responseBytes);
    var response = Encoding.UTF8.GetString(responseBytes, 0, bytes);
    
    if (response == "exit") break;
    
    message = $"Ваше сообщение: {response} - ПОЛУЧЕНО!";
    messageBytes = Encoding.UTF8.GetBytes(message);
    await socketToClient.SendAsync(messageBytes);
}

socketToClient.Shutdown(SocketShutdown.Both);
socketToClient.Close();

socket.Close();