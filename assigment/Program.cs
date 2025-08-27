namespace assigment
{
    internal class Program
    {
        #region Q3
        //static void ReverseQueue(Queue<int> q)
        //{
        //    Stack<int> stack = new Stack<int>();

        //    while (q.Count > 0)
        //    {
        //        stack.Push(q.Dequeue());
        //    }

        //    while (stack.Count > 0)
        //    {
        //        q.Enqueue(stack.Pop());
        //    }
        //} 
        #endregion

        #region Q4
        //static bool IsBalanced(string s)
        //{
        //    Stack<char> stack = new Stack<char>();

        //    foreach (char ch in s)
        //    {
        //        if (ch == '(' || ch == '[' || ch == '{')
        //        {
        //            stack.Push(ch);
        //        }
        //        else if (ch == ')' || ch == ']' || ch == '}')
        //        {
        //            if (stack.Count == 0) return false;

        //            char top = stack.Pop();

        //            if ((ch == ')' && top != '(') ||
        //                (ch == ']' && top != '[') ||
        //                (ch == '}' && top != '{'))
        //            {
        //                return false; 
        //            }
        //        }
        //    }

        //    return stack.Count == 0; 
        //}
        #endregion
        #region Q5
        //static int[] RemoveDuplicates(int[] arr)
        //{
        //    HashSet<int> seen = new HashSet<int>();
        //    List<int> result = new List<int>();

        //    foreach (int num in arr)
        //    {
        //        if (!seen.Contains(num))
        //        {
        //            seen.Add(num);
        //            result.Add(num);
        //        }
        //    }

        //    return result.ToArray();
        //} 
        #endregion
        #region Q6
        //static void RemoveOddNumbers(List<int> list)
        //{
        //    list.RemoveAll(x => x % 2 != 0);
        //} 
        #endregion

        #region Q9
        //static List<int> IntersectArrays(int[] arr1, int[] arr2)
        //{
        //    Dictionary<int, int> freq = new Dictionary<int, int>();
        //    List<int> result = new List<int>();

        //    foreach (int num in arr1)
        //    {
        //        if (freq.ContainsKey(num))
        //            freq[num]++;
        //        else
        //            freq[num] = 1;
        //    }

        //    foreach (int num in arr2)
        //    {
        //        if (freq.ContainsKey(num) && freq[num] > 0)
        //        {
        //            result.Add(num);
        //            freq[num]--;
        //        }
        //    }

        //    return result;
        //} 
        #endregion
        #region q11
        //static void ReverseFirstKElements(Queue<int> queue, int k)
        //{
        //    if (k <= 0 || k > queue.Count)
        //        return; 

        //    Stack<int> stack = new Stack<int>();

        //    for (int i = 0; i < k; i++)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }

        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }

        //    int remaining = queue.Count - k;
        //    for (int i = 0; i < remaining; i++)
        //    {
        //        queue.Enqueue(queue.Dequeue());
        //    }
        //} 
        #endregion

        static void Main(string[] args)
        {
            #region Q1
            //string[] firstLine = Console.ReadLine().Split();
            //int N = int.Parse(firstLine[0]);
            //int Q = int.Parse(firstLine[1]);

            //int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();

            //Array.Sort(arr);

            //for (int i = 0; i < Q; i++)
            //{
            //    int X = int.Parse(Console.ReadLine());

            //    int index = Array.BinarySearch(arr, X + 1);
            //    if (index < 0) index = ~index; 

            //    int countGreater = N - index;
            //    Console.WriteLine(countGreater);
            //} 
            #endregion
            #region Q2

            //int N = int.Parse(Console.ReadLine());

            //int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();

            //bool isPalindrome = true;

            //for (int i = 0; i < N / 2; i++)
            //{
            //    if (arr[i] != arr[N - i - 1])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(isPalindrome ? "YES" : "NO"); 
            #endregion

            #region Q3
            //Queue<int> q = new Queue<int>();
            //q.Enqueue(1);
            //q.Enqueue(2);
            //q.Enqueue(3);
            //q.Enqueue(4);
            //q.Enqueue(5);

            //Console.WriteLine("Original Queue: " + string.Join(" ", q));

            //ReverseQueue(q);

            //Console.WriteLine("Reversed Queue: " + string.Join(" ", q)); 
            #endregion
            #region Q4

            //string input = Console.ReadLine();

            //if (IsBalanced(input))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced"); 
            #endregion

            #region Q5
            //int[] arr = { 1, 2, 2, 3, 4, 3, 5, 1 };
            //int[] uniqueArr = RemoveDuplicates(arr);

            //Console.WriteLine("Array without duplicates: " + string.Join(" ", uniqueArr)); 
            #endregion
            #region Q6
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7 };

            //Console.WriteLine("Original List: " + string.Join(" ", numbers));

            //RemoveOddNumbers(numbers);

            //Console.WriteLine("After Removing Odds: " + string.Join(" ", numbers)); 
            #endregion
            #region Q7

            //Queue<object> queue = new Queue<object>();

            //queue.Enqueue(1);        
            //queue.Enqueue("Apple");  
            //queue.Enqueue(5.28);     

            //Console.WriteLine("Queue contents:");
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Q9
            //int[] arr1 = { 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4 };

            //List<int> intersection = IntersectArrays(arr1, arr2);

            //Console.WriteLine("[" + string.Join(", ", intersection) + "]"); 
            #endregion

            #region q11
            //Queue<int> queue = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            //int k = 3;

            //Console.WriteLine("Original Queue: " + string.Join(", ", queue));

            //ReverseFirstKElements(queue, k);

            //Console.WriteLine("After reversing first " + k + " elements: " + string.Join(", ", queue)); 
            #endregion
        }
    }
}
