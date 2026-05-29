namespace CerealAnalysis;
public class CsvReader
{
    public static List<Cereal> Read(string filePath)
    {
        var cereals = new List<Cereal>();
        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines.Skip(1))
        {
            string[] parts = line.Split(',');
            if (parts.Length < 16) continue;

            cereals.Add(new Cereal
            {
                Name         = parts[0],
                Manufacturer = parts[1],
                Calories     = int.Parse(parts[3]),
                Sugars       = int.Parse(parts[9]),
            });
        }

        return cereals;
    }
}
