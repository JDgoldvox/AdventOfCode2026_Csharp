
//part one
string[] lines = File.ReadAllLines("inputs/Day1.txt");

if(lines == null) 
{
    Console.Write("input null");
    return;
}


Dictionary<int, int> idCount = new Dictionary<int, int>();

foreach (string line in lines)
{
    int id = Int16.Parse(line);
    idCount[id] = idCount.GetValueOrDefault(id) + 1;
}

var ordered  = idCount
    .OrderByDescending(kvp => kvp.Value)
    .ToArray();


Console.WriteLine("part 1 answer:");
Console.WriteLine(ordered[0].Key * ordered[1].Key * ordered[2].Key);

//part two

Console.WriteLine("part 2 answer:");
Console.WriteLine(ordered[^1].Key * ordered[^2].Key * ordered[^3].Key);
                  

