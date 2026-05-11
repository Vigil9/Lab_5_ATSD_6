public class Student
{
    public string FullName { get; set; }
    public double AverageGrade { get; set; }
    public int Course { get; set; }
    public string Phone { get; set; }

    public string OperatorCode => Phone.Substring(0, 3);

    public override string ToString()
    {
        return $"{FullName} | {AverageGrade} | {Course} курс | {Phone}";
    }
}