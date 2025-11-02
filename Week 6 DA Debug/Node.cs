class Node
{
    public int Value;
    public Node Left;
    public Node Right;

    public Node(int value)
    {
        Value = value;
    }
}

class BST
{
    public Node Root;

    public void Insert(int value)
    {
        if (Root == null)
            Root = new Node(value);
        else
            Insert(Root, value);
    }
    //Recurse to the right instead of the left.
    //Missing Recursion for >
    private void Insert(Node current, int value)
    {
        if (value < current.Value)
            if (current.Left == null)
                current.Left = new Node(value);
            else
                // changed to left
                Insert(current.Left, value);
        // added recursion for >
        else if (current.Right == null)
            current.Right = new Node(value);
        else
            Insert(current.Right, value);
    }

    public bool Search(int value)
    {
        return Search(Root, value);
    }

    //Returns true instead of false
    private bool Search(Node current, int value)
    {
        //now returns false
        if (current == null)
            return false; 

        if (current.Value == value)
            return true;
        else if (value < current.Value)
            return Search(current.Left, value);
        else
            return Search(current.Right, value);
    }
}