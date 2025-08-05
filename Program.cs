internal class Program
{
    private static void Main(string[] args)
    {
        #region q1
        //. Given an array  consists of  numbers with size N and number of queries,
        //in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
        int N = 5;
        int[] arr = { 1, 3, 5, 7, 9 };
        int[] queries = { 4, 8, 1 };
        List<int> results = CountGreaterThanX(arr, queries);
        foreach (var count in results)
        {
            Console.WriteLine(count);
        }



        #endregion
        #region q3

        //. Given a Queue, implement a function to reverse the elements of a queue using a stack.
        //Queue<int> queue = new Queue<int>();
        ////Stack<int> stack = new Stack<int>();
        //queue.Enqueue(1);
        //queue.Enqueue(2);
        //queue.Enqueue(3);
        //queue.Enqueue(4);
        //queue.Enqueue(5);
        //queue.Enqueue(6);
        //queue.Enqueue(7);
        //queue.Enqueue(8);
        //queue.Enqueue(9);
        //queue.Enqueue(10);


        //static void ReverseQueue(Queue<int> queue)

        //{

        //    Stack<int> stack = new Stack<int>();
        //    while (queue.Count > 0)

        //        stack.Push(queue.Dequeue());


        //    while (stack.Count > 0)

        //        queue.Enqueue(stack.Pop());

        //}


        //ReverseQueue(queue);

        //foreach (var item in queue)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion
        #region q5 
        //5. Given an array, implement a function to remove duplicate elements from an array.


        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 1, 2, 3, 4, 5 };
        //static int[] RemoveDuplicates(int[] arr)
        //{
        //    HashSet<int> set = new HashSet<int>(arr);
        //    return set.ToArray();
        //}
        //int[] uniqueArray = RemoveDuplicates(arr);
        //Console.WriteLine("Array after removing duplicates:");
        //foreach (var item in uniqueArray)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion

        #region q6
        //6. Given an array list , implement a function to remove all odd numbers from it.

        //ArrayList arrayList = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        //static void RemoveOddNumbers(ArrayList arrayList)
        //{
        //    for (int i = arrayList.Count - 1; i >= 0; i--)
        //    {
        //        if ((int)arrayList[i] % 2 != 0)
        //        {
        //            arrayList.RemoveAt(i);
        //        }
        //    }
        //}
        //RemoveOddNumbers(arrayList);
        //Console.WriteLine("ArrayList after removing odd numbers:");
        //foreach (var item in arrayList)
        //{
        //    Console.WriteLine(item);
        //}




        #endregion

        #region q7
        //7. Implement a queue that can hold different data types. 
        //        And insert the following data:
        //        queue.Enqueue(1)
        //queue.Enqueue(“Apple”)
        //queue.Enqueue(5.28)



        //Queue queue = new Queue();
        //queue.Enqueue(1);
        //queue.Enqueue("Apple");
        //queue.Enqueue(5.28);

        //foreach (var item in queue)
        //{
        //    Console.WriteLine(item);
        //}


        #endregion
    }



    static List<int> CountGreaterThanX(int[] arr, int[] queries)
    {
        Array.Sort(arr);
        List<int> results = new List<int>();
        foreach (int x in queries)
        {
            int index = Array.BinarySearch(arr, x);
            if (index < 0)
            {
                index = ~index;
            }
            else
            {
                while (index < arr.Length && arr[index] == x)
                {
                    index++;
                }
            }
            int count = arr.Length - index;
            results.Add(count);
        }
        return results;
    }

}