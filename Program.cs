using CerealAnalysis;

List<Cereal> cereals = CsvReader.Read("cereal.csv");

var names = cereals.Select(c => c.Name);
Console.WriteLine("Cereal names");
foreach (var name in names)
    Console.WriteLine(name);
    

var healthy = cereals.Where(c => c.Sugars <= 6);
Console.WriteLine("Healthy cereals" );
foreach (var c in healthy)
    Console.WriteLine($"{c.Name} — {c.Sugars}g sugar");


 var byBrand = cereals.GroupBy(c => c.Manufacturer);
Console.WriteLine(" Cereals by manufacturer ");
foreach (var group in byBrand)
   {
    Console.WriteLine($"{group.Key}:");
    foreach (var c in group)
        Console.WriteLine($"  - {c.Name}");
}