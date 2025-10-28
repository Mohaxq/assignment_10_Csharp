using System.Collections;

namespace assign10
{
    internal class Program
    {
        public static void reverse(ref ArrayList arr)
        {
            int start = 0;
            int end = arr.Count - 1;
            while (start < end)
            {
                object temp = arr[start];
                arr[start] = arr[end];
                arr[end] = temp;
                start++;
                end--;
            }
        }
        public static void ta(ref ArrayList arr, int t, int index, List<int> current, ref List<List<int>> ans)
        {
            if (t == 0)
            {
                ans.Add(new List<int>(current));
                return;
            }
            if (t < 0 || index >= arr.Count)
            {
                return;
            }
            current.Add((int)arr[index]);
            ta(ref arr, t - (int)arr[index], index + 1, current, ref ans);
            current.RemoveAt(current.Count - 1);
            ta(ref arr, t, index + 1, current, ref ans);
        }
        static void Main(string[] args)
        {
            //1 by adding flag to check for if there is no swap -> array is sorted
            /*int[] arr = { 64, 34, 25, 12, 22, 11, 90 };
            for (int i = 0; i < arr.Length - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                // If no two elements were swapped by inner loop, then break
                if (!swapped)
                    break;
            }
            Console.WriteLine("Sorted array: ");
            foreach (var item in arr)
            {
                Console.Write(item + " ");
            }*/

            //2
            /*ArrayList arrList = new ArrayList() { 64, 34, 25, 12, 22, 11, 90 };
            reverse(ref arrList);
            foreach (var item in arrList)
            {
                Console.Write(item + " ");
            }*/

            //3

            /*int size = Convert.ToInt32(Console.ReadLine());
            int q = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            Array.Sort(arr);
            for (int i = 0; i < q; i++)
            {
                int l = Convert.ToInt32(Console.ReadLine());
                int cnt = 0;
                for (int j = 0; j < size; j++)
                {
                    if (arr[j] > l)
                    {
                        cnt++;
                    }
                    
                }
                Console.WriteLine(cnt);

            }*/

            //4
            /*Console.WriteLine("enter the size");
            int size = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            int l = 0,r = size - 1;
            while (l < r)
            {
                if (arr[l] != arr[r])
                {
                    Console.WriteLine("it is not palindrome");
                    return;
                }
                l++; r--;
            }
            Console.WriteLine("it is palindrome");*/

            //5

            /*Queue<int> queue = new Queue<int>();
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            queue.Enqueue(40);
            queue.Enqueue(50);
            Stack<int> stack = new Stack<int>();
            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }
            while (stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }*/

            //6
            /*Stack<char> stack = new Stack<char>();
            string str = Console.ReadLine();
            foreach (char c in str)
            {
                if(c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0)
                    {
                        Console.WriteLine("Not Balanced");
                        return;
                    }
                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                    {
                        Console.WriteLine("Not Balanced");
                        return;
                    }
                }
            }
            Console.WriteLine("Balanced");*/

            //7
            /*int []arr = new int[6]{0,0,2,3,9,9};
            Array.Sort(arr);
            int idx = 0;
            int[] ans = new int[10];
            for (int i = 0; i < arr.Length; i++)
            {
                bool found = false;
                for(int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    ans[idx++] = arr[i];
                }
            }
            for (int i = 0; i < idx; i++)
            {
                Console.Write(ans[i] + " ");
            }*/

            //8
            /*int[] arr = new int[6] { 2,1,3,6,12,7 };
            Array.Sort(arr);
            int idx = 0;
            int[] ans = new int[10];
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i]%2==0)ans[idx++] = arr[i];
            }
            for (int i = 0; i < idx; i++)
            {
                Console.Write(ans[i] + " ");
            }*/

            //9

            //10
            /*Stack<int> stack = new Stack<int>();
            Console.WriteLine("enter target");
            int target = Convert.ToInt32(Console.ReadLine());
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Push(40);
            stack.Push(50);
            int position = 1;
            while(stack.Count > 0)
            {
                int top = stack.Pop();
                if (top == target)
                {
                    Console.WriteLine("Position: " + position);
                    return;
                }
                position++;
            }
            Console.WriteLine("Not Found");
            */

            //11
            /*Console.WriteLine("enter size 1");
            int size1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter size 2");
            int size2 = Convert.ToInt32(Console.ReadLine());
            int[] arr1 = new int[size1];
            int[] arr2 = new int[size2];
            for (int i = 0; i < size1; i++)
            {
                arr1[i] = Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < size2; i++)
            {
                arr2[i] = Convert.ToInt32(Console.ReadLine());
            }
            
            List<int> ans = new List<int>();
            Dictionary<int,int> freq = new Dictionary<int,int>();
            for (int i = 0; i < size1; i++)
            {
                if (!freq.ContainsKey(arr1[i]))
                {
                    freq[arr1[i]] = 1;
                }
                else
                {
                    freq[arr1[i]]++;
                }
            }
            for (int i = 0; i < size2; i++)
            {
                if (freq.ContainsKey(arr2[i]) && freq[arr2[i]] > 0)
                {
                    ans.Add(arr2[i]);
                    freq[arr2[i]]--;
                }
            }
            foreach (var item in ans)
            {
                Console.Write(item + " ");
            }*/

            //12
            /*Console.WriteLine("enter size");
            int size = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter target sum");
            int target = Convert.ToInt32(Console.ReadLine());
            ArrayList arr = new ArrayList();
            for (int i = 0; i < size; i++)
            {
                int x = Convert.ToInt32(Console.ReadLine());
                arr.Add(x);
            }
            List<List<int>> ans = new List<List<int>>();
            ta(ref arr, target, 0, new List<int>(), ref ans);
            // worked as take or leave element
            foreach (var list in ans)
            {
                foreach (var item in list)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();
            }*/

            //13
            /*Queue<int> queue = new Queue<int>();
            queue.Enqueue(10);
            queue.Enqueue(20);
            queue.Enqueue(30);
            queue.Enqueue(40);
            queue.Enqueue(50);
            Console.WriteLine("enter the k elements");
            int k = Convert.ToInt32(Console.ReadLine());
            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
            int size = queue.Count - k;
            for (int i = 0; i < size; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
            while (queue.Count > 0)
            {
                Console.WriteLine(queue.Dequeue());
            }*/
        }
    }
}
