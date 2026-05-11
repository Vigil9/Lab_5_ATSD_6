public class Node
{
    public Student Data;
    public Node Left;
    public Node Right;
    public int Height;

    public Node(Student data)
    {
        Data = data;
        Height = 1;
    }
}