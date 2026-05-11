using System;
using System.Collections.Generic;

public class BST
{
    private Node root;

    // Главный метод вставки
    public void Insert(Student data)
    {
        root = InsertRec(root, data);
    }

    private Node InsertRec(Node node, Student data)
    {
        if (node == null)
            return new Node(data);

        int compare = Compare(data, node.Data);

        if (compare < 0)
            node.Left = InsertRec(node.Left, data);
        else
            node.Right = InsertRec(node.Right, data);

        return node;
    }

    // 🔥 КЛЮЧЕВОЙ МЕТОД СРАВНЕНИЯ
    private int Compare(Student a, Student b)
    {
        int opCompare = a.OperatorCode.CompareTo(b.OperatorCode);

        if (opCompare != 0)
            return opCompare;

        // если оператор одинаковый → сравниваем весь номер
        return a.Phone.CompareTo(b.Phone);
    }

    // Поиск по оператору
    public Student SearchByOperator(string op)
    {
        return SearchRec(root, op);
    }

    private Student SearchRec(Node node, string op)
    {
        if (node == null)
            return null;

        if (node.Data.OperatorCode == op)
            return node.Data;

        if (op.CompareTo(node.Data.OperatorCode) < 0)
            return SearchRec(node.Left, op);

        return SearchRec(node.Right, op);
    }

    // Обход в ширину (как требует методичка)
    public void BFS()
    {
        if (root == null) return;

        Queue<Node> queue = new Queue<Node>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            Console.WriteLine(current.Data);

            if (current.Left != null) queue.Enqueue(current.Left);
            if (current.Right != null) queue.Enqueue(current.Right);
        }
    }
}