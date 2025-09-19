// Elev: Eros Alem
// Labb 1
// NEU25G

Console.WriteLine("Mata in en text: ");
string input = Console.ReadLine();
Console.WriteLine();

int maxBlocks = input.Length;
int[] blockStart = new int[maxBlocks];
int[] blockEnd = new int[maxBlocks];
string[] blockValue = new string[maxBlocks];
int blockCount = 0;
long totalSum = 0;

for (int start = 0; start < input.Length; start++)
{
    for (int length = 2; start + length <= input.Length; length++)
    {
        string currentBlock = input.Substring(start, length);

        bool allDigits = true;
        for (int k = 0; k < currentBlock.Length; k++)
        {
            if (!char.IsDigit(currentBlock[k]))
            {
                allDigits = false;
                break;
            }
        }

        if (allDigits && ValidBlock(currentBlock))
        {
            blockStart[blockCount] = start;
            blockEnd[blockCount] = start + length - 1;
            blockValue[blockCount] = currentBlock;
            totalSum += long.Parse(currentBlock);
            blockCount++;
        }
    }
}

for (int i = 0; i < blockCount; i++)
{
    for (int j = 0; j < input.Length; j++)
    {
        if (j >= blockStart[i] && j <= blockEnd[i])
            Console.ForegroundColor = ConsoleColor.Red;
        else
            Console.ForegroundColor = ConsoleColor.White;

        Console.Write(input[j]);
    }
    Console.WriteLine();
}

Console.ForegroundColor = ConsoleColor.White;

Console.WriteLine();
Console.WriteLine($"Totala summan för alla matchade strängar är: {totalSum}");

static bool ValidBlock(string block)
{
    if (block.Length < 2) return false;

    char firstNum = block[0];
    char lastNum = block[block.Length - 1];

    if (firstNum != lastNum) return false;

    for (int i = 1; i < block.Length - 1; i++)
    {
        if (block[i] == firstNum)
            return false;
    }

    return true;
}