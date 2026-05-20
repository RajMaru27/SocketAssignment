namespace ServerApp.Repositories;

public class DataRepository
{
    private Dictionary<string, Dictionary<string, int>> data
        = new Dictionary<string, Dictionary<string, int>>();

    public DataRepository()
    {
        data["SetA"] = new Dictionary<string, int>();
        data["SetA"]["One"] = 1;
        data["SetA"]["Two"] = 2;

        data["SetB"] = new Dictionary<string, int>();
        data["SetB"]["Three"] = 3;
        data["SetB"]["Four"] = 4;
    }

    public int? GetValue(string setName, string key)
    {
        if (data.ContainsKey(setName))
        {
            if (data[setName].ContainsKey(key))
            {
                return data[setName][key];
            }
        }

        return null;
    }
}