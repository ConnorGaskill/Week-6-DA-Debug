namespace Week_6_DA_Debug
{
    internal class Program
    {
        static void Main(string[] args)
        {

            BST bst = new BST();

            bst.Insert(10);
            bst.Insert(5);
            bst.Insert(15);
            bst.Insert(3);
            bst.Insert(7);
            bst.Insert(12);
            bst.Insert(18);

            //true
            Console.WriteLine(bst.Search(7));

            //false
            Console.WriteLine(bst.Search(11));

            //root = true
            Console.WriteLine(bst.Search(10));


        }
    }
}
