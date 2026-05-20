using ServerApp.Repositories;

namespace ServerApp.Services;

public class SocketService
{
    private DataRepository repository;

    public SocketService()
    {
        repository = new DataRepository();
    }

    public async Task<string> ProcessRequest(string request)
    {
        if (string.IsNullOrWhiteSpace(request))
        {
            return "INVALID REQUEST";
        }

        string[] parts = request.Split('-');

        if (parts.Length != 2)
        {
            return "INVALID FORMAT";
        }

        string setName = parts[0];
        string key = parts[1];

        int? value = repository.GetValue(setName, key);

        if (value == null)
        {
            return "EMPTY";
        }

        string result = "";

        for (int i = 0; i < value; i++)
        {
            result += DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");

            if (i < value - 1)
            {
                result += "\n";
            }

            await Task.Delay(1000);
        }

        return result;
    }
}