
var pascalRows = GeneratePascalTriangle(16);
for (int row = 0; row < pascalRows.Count; row++)
{
    addPadding(6, ((pascalRows[pascalRows.Count - 1].Count - row) * 6) / 2);
    for (int i = 0; i < pascalRows[row].Count; i++)
    {
        var number = pascalRows[row][i];
        Console.Write(number);
        for (int x = 0; x < 6 - (number.ToString().Length); x++)
        {
            Console.Write(" ");
        }
    }
    Console.WriteLine();
}

//var pascalRows = GeneratePascalTriangle(60);
//for (int row = 0; row < pascalRows.Count; row++)
//{
//    addPadding(2, ((pascalRows[pascalRows.Count - 1].Count - row) * 2) / 2);

//    for (int i = 0; i < pascalRows[row].Count; i++)
//    {
//        var number = pascalRows[row][i];
//        if (number % 2 == 0)
//        {
//            Console.Write(" #");
//        }
//        else
//        {
//            Console.Write("  ");
//        }
//    }
//    Console.WriteLine();
//}

static List<List<int>> GeneratePascalTriangle(int rows)
{
    var pascalRows = new List<List<int>>();

    for (int i = 0; i < rows; i++)
    {
        var row = new List<int>();
        for (int j = 0; j <= i; j++)
        {
            if (j == 0 || j == i)
            {
                row.Add(1);
            }
            else
            {
                row.Add(pascalRows[i - 1][j - 1] + pascalRows[i - 1][j]);
            }
        }
        pascalRows.Add(row);
    }

    return pascalRows;
}

static void addPadding(int padSize, int paddingCount)
{
    for (int padding = 0; padding < paddingCount; padding++)
    {
        Console.Write(" ");
    }
}