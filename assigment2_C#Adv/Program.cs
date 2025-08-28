using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace assigment2_C_Adv
{


    internal class Program
    {
        #region Q3
        public static void Reverse(Queue<int> q)
        {
            Stack<int> stack = new Stack<int>();
            while (q.Count > 0)
            {
                stack.Push(q.Dequeue());
            }
            while (stack.Count > 0)
            {
                q.Enqueue(stack.Pop());
            }
        }
        #endregion

        #region Q4
        static bool Balanced(string str)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in str)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0) return false;

                    char top = stack.Pop();

                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }
        #endregion

        #region Q5
        public static int[] Duplicates(int[] arr)
        {
            List<int> list = new List<int>();
            foreach (int i in arr)
            {
                if (!list.Contains(i))
                {
                    list.Add(i);
                }
            }
            return list.ToArray();
        }
        #endregion

        #region Q6
        public static void NoOdd(ArrayList arr)
        {
            List<int> list = new List<int>();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                int num = (int)list[i];
                if (num % 2 != 0)
                {
                    list.RemoveAt(i);
                }
            }
        }
        #endregion

        #region Q8
        static Stack<int> IntoStack(int[] arr)
        {
            Stack<int> stack = new Stack<int>();
            foreach (int i in arr)
            {
                stack.Push(i);
            }
            return stack;
        }
        static void Search(Stack<int> stack, int target)
        {
            int count = 0;
            bool found = false;

            while (stack.Count > 0)
            {
                count++;
                int top = stack.Pop();

                if (top == target)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    found = true;
                    break;
                }
                if (!found)
                {
                    Console.WriteLine("Target was not found");
                }
            }
        }
        #endregion

        #region Q9
        public static int[] Counter(int[] arr1, int[]arr2)
        {
            List<int> list1 = new List<int>();
            Array.Sort(arr1);
            Array.Sort(arr2);

            List<int> result = new List<int>();

            int i = 0, j = 0;
            while (i < arr1.Length && j < arr2.Length)
            {
                if (arr1[i] == arr2[j])
                {
                    result.Add(arr1[i]);
                    i++;
                    j++;
                }
                else if (arr1[i] < arr2[j])
                {
                    i++;
                }
                else
                {
                    j++;
                }
            }

            return result.ToArray();
        }
        #endregion

        #region Q10
        static ArrayList FindSub(ArrayList list, int target)
        {
            int start = 0;
            int sum = 0;

            for (int end = 0; end < list.Count; end++)
            {
                sum += (int)list[end];
                while (sum > target && start <= end)
                {
                    sum -= (int)list[start];
                    start++;
                }
                if (sum == target)
                {
                    ArrayList subList = new ArrayList();
                    for (int i = start; i <= end; i++)
                    {
                        subList.Add(list[i]);
                    }
                    return subList;
                }
            }

            return null; 
        }
        #endregion

        #region Q11
        static void ReverseFirstK(Queue<int> q, int k)
        {
            if (k <= 0 || k > q.Count)
            {
                Console.WriteLine("Invalid K value");
                return;
            }

            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < k; i++)
            {
                stack.Push(q.Dequeue());
            }

            while (stack.Count > 0)
            {
                q.Enqueue(stack.Pop());
            }
            int r = q.Count - k;
            for (int i = 0; i < r; i++)
            {
                q.Enqueue(q.Dequeue());
            }
        }
        #endregion
        static void Main(string[] args)
        {
            #region Q1
            ////got help in this cause i didn't understand the question

            //string[] firstLine = Console.ReadLine().Split();
            //int n = int.Parse(firstLine[0]);   
            //int q = int.Parse(firstLine[1]);
            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //for (int i = 0; i < q; i++)
            //{
            //    int x = int.Parse(Console.ReadLine());
            //    int count = 0;

            //    foreach (int num in arr)
            //    {
            //        if (num > x)
            //            count++;
            //    }

            //    Console.WriteLine(count);
            //}

            #endregion

            #region Q2
            //// write space between each number while entring the array
            //int n = int.Parse(Console.ReadLine());
            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //Stack<int> stack = new Stack<int>();
            //foreach (int i in arr)
            //{
            //    stack.Push(i);
            //}

            //bool isplayndrome = true;
            //foreach (int i in arr)
            //{
            //    if (i != stack.Pop())
            //    {
            //        isplayndrome = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(isplayndrome ? "YES" : "NO");

            #endregion

            #region Q3
            //Queue<int> q = new Queue<int>();
            //q.Enqueue(1);
            //q.Enqueue(2);
            //q.Enqueue(3);
            //q.Enqueue(4);
            //q.Enqueue(5);
            //Console.WriteLine("Original Queue: " + string.Join(" ", q));

            //Reverse(q);

            //Console.WriteLine("Reversed Queue: " + string.Join(" ", q));
            #endregion

            #region Q4
            //Console.WriteLine("Enter your String");
            //string input = Console.ReadLine();

            //if (Balanced(input))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");
            #endregion

            #region Q5
            //int[] arr = { 1, 2, 3, 4, 4, 2, 5, 1 };
            //int[] RmvDuplicates = Duplicates(arr);

            //Console.WriteLine("Without Duplicates: " + string.Join(" ", RmvDuplicates));
            #endregion

            #region Q6
            //ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5, 6, 7 , 8, 9, 10};
            //Console.WriteLine("Original List: " + string.Join(" ", arr.ToArray()));
            //NoOdd(arr);
            //Console.WriteLine("After Removing Odd: " + string.Join(" ", arr.ToArray()));
            #endregion

            #region Q7

            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);          
            //queue.Enqueue("Apple");    
            //queue.Enqueue(5.28);       

            //Console.WriteLine("Queue elements:");
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q8
            //int[] numbers = { 1, 2, 3, 4, 5, 7, 10 };
            //Stack<int> stack = IntoStack(numbers);

            //Console.WriteLine("Enter Number to search:");
            //int target = int.Parse(Console.ReadLine());
            //Search(stack, target);
            #endregion

            #region Q9
            //int[] arr1 = { 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4 };

            //int[] intersection = Counter(arr1, arr2);

            //Console.WriteLine("[" + string.Join(", ", intersection) + "]");
            #endregion

            #region Q10
            //ArrayList list = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;
            //ArrayList result = FindSub(list, target);
            //if (result != null)
            //    Console.WriteLine("[" + string.Join(", ", result.ToArray()) + "]");
            //else
            //    Console.WriteLine("No sub list found");
            #endregion

            #region Q11
            //Queue<int> q = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            //int k = 3;

            //Console.WriteLine("Original : " + string.Join(", ", q));

            //ReverseFirstK(q, k);

            //Console.WriteLine("Modified : " + string.Join(", ", q));
            #endregion

        }
    }
   }


