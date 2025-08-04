internal class Program
{
    private static void Main(string[] args)
    {
        #region q3

        //. Given a Queue, implement a function to reverse the elements of a queue using a stack.
        Queue<int> queue = new Queue<int>();
        //Stack<int> stack = new Stack<int>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        queue.Enqueue(4);
        queue.Enqueue(5);
        queue.Enqueue(6);
        queue.Enqueue(7);
        queue.Enqueue(8);
        queue.Enqueue(9);
        queue.Enqueue(10);


        static void ReverseQueue(Queue<int> queue)

        {

            Stack<int> stack = new Stack<int>();
            while (queue.Count > 0)

                stack.Push(queue.Dequeue());


            while (stack.Count > 0)

                queue.Enqueue(stack.Pop());

        }


        ReverseQueue(queue);

        foreach (var item in queue)
        {
            Console.WriteLine(item);
        }
        #endregion

    }
}