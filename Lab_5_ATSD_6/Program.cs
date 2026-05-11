using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();
        Student[] students = new Student[20];

        for (int i = 0; i < students.Length; i++)
        {
            students[i] = new Student
            {
                FullName = $"Student {i}",
                AverageGrade = Math.Round(rand.NextDouble() * 100, 2),
                Course = rand.Next(1, 5),
                Phone = "097" + rand.Next(1000000, 9999999)
            };
        }

        // Сортировка для интерполяционного поиска
        Array.Sort(students, (a, b) => a.AverageGrade.CompareTo(b.AverageGrade));

        Console.WriteLine("Массив студентов:");
        foreach (var s in students)
            Console.WriteLine(s);

        double key = students[5].AverageGrade;

        var result = Search.InterpolationSearch(students, key);

        Console.WriteLine("\nРезультат поиска:");
        Console.WriteLine(result != null ? result.ToString() : "Не найден");
    }
}