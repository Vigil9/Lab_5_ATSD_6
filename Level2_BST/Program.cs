using System;

class Program
{
    static void Main()
    {
        BST tree = new BST();
        Random rand = new Random();

        string[] operators = { "097", "050", "066", "099" };

        for (int i = 0; i < 20; i++)
        {
            string op = operators[rand.Next(operators.Length)];

            tree.Insert(new Student
            {
                FullName = $"Student {i}",
                AverageGrade = rand.Next(60, 100),
                Course = rand.Next(1, 5),
                Phone = op + rand.Next(1000000, 9999999)
            });
        }

        Console.WriteLine("BST (обход в ширину):");
        tree.BFS();

        Console.WriteLine("\nПоиск по оператору (097):");
        var result = tree.SearchByOperator("097");

        Console.WriteLine(result != null ? result.ToString() : "Не найден");
    }
}