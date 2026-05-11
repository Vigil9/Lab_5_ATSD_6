using System;
using System.Collections.Generic;

public class AVL
{
    private Node root;

    // ===== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ =====

    private int Height(Node n)
    {
        return n == null ? 0 : n.Height;
    }

    private int Balance(Node n)
    {
        return n == null ? 0 : Height(n.Left) - Height(n.Right);
    }

    // 🔥 СРАВНЕНИЕ (как во 2 уровне)
    private int Compare(Student a, Student b)
    {
        int opCompare = a.OperatorCode.CompareTo(b.OperatorCode);

        if (opCompare != 0)
            return opCompare;

        return a.Phone.CompareTo(b.Phone);
    }

    // ===== РОТАЦИИ =====

    private Node RotateRight(Node y)
    {
        Node x = y.Left;
        Node t2 = x.Right;

        x.Right = y;
        y.Left = t2;

        y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;
        x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;

        return x;
    }

    private Node RotateLeft(Node x)
    {
        Node y = x.Right;
        Node t2 = y.Left;

        y.Left = x;
        x.Right = t2;

        x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;
        y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;

        return y;
    }

    // ===== ВСТАВКА =====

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

        // обновляем высоту
        node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));

        int balance = Balance(node);

        // ===== БАЛАНСИРОВКА =====

        // LL
        if (balance > 1 && Compare(data, node.Left.Data) < 0)
            return RotateRight(node);

        // RR
        if (balance < -1 && Compare(data, node.Right.Data) > 0)
            return RotateLeft(node);

        // LR
        if (balance > 1 && Compare(data, node.Left.Data) > 0)
        {
            node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }

        // RL
        if (balance < -1 && Compare(data, node.Right.Data) < 0)
        {
            node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }

        return node;
    }

    // ===== ПОИСК =====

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

    // ===== BFS =====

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