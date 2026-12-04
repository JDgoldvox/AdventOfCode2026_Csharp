
using System.IO;

int distance = 0;
char[] colours = { 'r', 'o', 'y', 'g', 'b', 'v' };
int index = 0;
Dictionary<int, int> instructionCounts = new Dictionary<int, int>();


try
{
    // part 1 *************************************************************************
    
    StreamReader stream = new StreamReader("inputs/Day2.txt");
    
    while (!stream.EndOfStream)
    {
        char instruction = (char)stream.Read();
        CalculateDistance(instruction);
        instructionCounts[instruction] = instructionCounts.GetValueOrDefault(instruction) + 1;
    }
    stream.Close();
    Console.WriteLine("part 1 answer: " + distance);
    
    // part 2 *************************************************************************
    distance = 0;
    index = 0;
    
    while (instructionCounts.Count > 0)
    {
        int searchIndex = index;
        
        //loop backwards to find best instruction
        for (int i = 0; i < 6; i++)
        {
            if (searchIndex < 0) searchIndex = colours.Length - 1;
            char currentInstruction = colours[searchIndex];
                
            if (instructionCounts.ContainsKey(currentInstruction) && instructionCounts[currentInstruction] > 0)
            {
                instructionCounts[currentInstruction]--;
                if(instructionCounts[currentInstruction] == 0) instructionCounts.Remove(currentInstruction);
                
                break;
            }
            
            searchIndex--;
        }

        //check index, go backwards to find best instruction
        Console.Write(colours[searchIndex]);
        CalculateDistance(colours[searchIndex]);
    }
    
    Console.WriteLine("");
    Console.WriteLine("part 2 answer: " + distance);
}
catch (Exception e)
{
    Console.Write(e.Message);
}

void CalculateDistance(char instruction)
{
    do
    {
        index++;
        distance++;
        if (index > colours.Length - 1) index = 0;
    }
    while(instruction != colours[index]);
}