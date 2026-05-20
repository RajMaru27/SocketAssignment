using System.Net;
using System.Net.Sockets;
using System.Text;
using ServerApp.Services;

TcpListener server = new TcpListener(IPAddress.Any, 5000);

SocketService socketService = new SocketService();

server.Start();

Console.WriteLine("Server started on port 5000...");

while (true)
{
    TcpClient client = await server.AcceptTcpClientAsync();

    Console.WriteLine("Client connected");

    _ = Task.Run(async () =>
    {
        try
        {
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];

            int byteCount = await stream.ReadAsync(buffer);

            string request =
                Encoding.UTF8.GetString(buffer, 0, byteCount);

            Console.WriteLine($"Received: {request}");

            string response =
                await socketService.ProcessRequest(request);

            byte[] responseBytes =
                Encoding.UTF8.GetBytes(response);

            await stream.WriteAsync(responseBytes);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            client.Close();
        }
    });
}