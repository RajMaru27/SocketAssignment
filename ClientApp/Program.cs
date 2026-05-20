using System.Net.Sockets;
using System.Text;

TcpClient client = new TcpClient();

await client.ConnectAsync("127.0.0.1", 5000);

Console.WriteLine("Connected to server");

NetworkStream stream = client.GetStream();

Console.Write("Enter request: ");

string request = Console.ReadLine()!;

byte[] requestBytes = Encoding.UTF8.GetBytes(request);

await stream.WriteAsync(requestBytes);

byte[] buffer = new byte[1024];

int byteCount = await stream.ReadAsync(buffer);

string response =
    Encoding.UTF8.GetString(buffer, 0, byteCount);

Console.WriteLine("\nServer Response:");

Console.WriteLine(response);

client.Close();
Console.ReadLine();