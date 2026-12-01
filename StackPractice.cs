using System;
using System.Collections.Generic;
using System.Text;

namespace AdirEf11th
{
    public class StackPractice
    {
        public static void StackPractice_UT()
        {
            Stack<int> stk = new Stack<int>();
            Stack<string> stks = new Stack<string>();
            Stack<int> stk2 = new Stack<int>();
            string str = "I love computer science";

            stk.Push(1);
            stk.Push(10);
            stk.Push(21);
            stk.Push(17);
            stk.Push(7);
            stk.Push(71);
            stk.Push(102);

            stks.Push("url1");
            stks.Push("url2");
            stks.Push("url3");
            stks.Push("url4");
            stks.Push("url5");
            stks.Push("url6");
            stks.Push("url7");
            stks.Push("url8");
            stks.Push("url9");

            stk2.Push(1);
            stk2.Push(10);
            stk2.Push(21);
            stk2.Push(57);
            stk2.Push(70);
            stk2.Push(21);
            stk2.Push(12);

            //Console.WriteLine(Question5(stk));
            //Console.WriteLine(stk);
            //Console.WriteLine(Question6(stk));
            //Console.WriteLine(Question7(stks, "Back"));
            //Console.WriteLine(Question7(stks, "BackX"));
            //Console.WriteLine(Question8(stk, stk2));
            //Console.WriteLine(Question9A(stk, 17));
            //Console.WriteLine(Question9B(stk, 102));
            //Console.WriteLine(Question10B(stk, stk2));
            //Question11(stk2);
            Console.WriteLine(Question15A(stk));
            //Question16(str);
        }

        public static Stack<int> CopyStack(Stack<int> stk)
        {
            Stack<int> temp = new Stack<int>();
            Stack<int> copyStk = new Stack<int>();
            int val;

            while (!stk.IsEmpty())
            {
                temp.Push(stk.Pop());
            }

            while (!temp.IsEmpty())
            {
                val = temp.Top();
                copyStk.Push(val);
                stk.Push(temp.Pop());
            }

            return copyStk;
        }
        
        public static bool SearchS(Stack<int> stk, int x)
        {
            Stack<int> copyStk = CopyStack(stk);
            while (!stk.IsEmpty())
            {
                if (stk.Pop() == x)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool Search(Stack<int> stk, int x)
        {
            Stack<int> temp = new Stack<int>();
            bool b = false;
            int a;

            while (!stk.IsEmpty() && !b)
            {
                a = stk.Pop();
                if (x == a)
                {
                    b = true;
                }
                temp.Push(a);
            }

            while (!temp.IsEmpty())
            {
                stk.Push(temp.Pop());
            }

            return b;
        }

        public static bool Question5(Stack<int> s)
        {
            int val1 = s.Top();
            int val2 = s.Top();
            bool con = true;

            while (!s.IsEmpty())
            {
                s.Pop();
                if (!s.IsEmpty())
                {
                    val2 = s.Top();
                    con = con && val1 >= val2;
                    val1 = s.Top();
                }
            }

            return con;
        }

        public static Stack<int> Question6(Stack<int> stk)
        {
            int num;
            Stack<int> rev = new Stack<int>();
            Stack<int> newStk = new Stack<int>();

            if (!stk.IsEmpty())
            {
                num = stk.Pop();
                while (!stk.IsEmpty())
                {
                    rev.Push(stk.Pop());
                }
                rev.Push(num);

                while (!rev.IsEmpty())
                {
                    newStk.Push(rev.Pop());
                }
            }
            return newStk;
        }

        public static string Question7(Stack<string> urls, string option)
        {
            string urlResult = "";
            int x;
            
            if (option == "Back")
            {
                if (!urls.IsEmpty())
                {
                    urls.Pop();
                    urlResult = urls.Top();
                }
            }

            else if (option == "BackX")
            {
                Console.Write("Enter X: ");
                x = int.Parse(Console.ReadLine());

                for (int i = 0; i < x; i++)
                {
                    if (!urls.IsEmpty())
                    {
                        urls.Pop();
                    }
                }

                if (!urls.IsEmpty())
                {
                    urlResult = urls.Top();
                }
            }

            return urlResult;
        }

        public static bool Question8(Stack<int> stk1, Stack<int> stk2)
        {
            bool con = true;
            int val;
            
            while (!stk1.IsEmpty())
            {
                val = stk1.Pop();
                con = con && Search(stk2, val);
            }

            return con;
        }

        public static bool Question9A(Stack<int> stk, int num) //O(n)
        {
            bool con = false;

            while (!stk.IsEmpty())
            {
                if (stk.Pop() == num)
                {
                    con = true;
                }
            }

            return con;
        }

        public static bool Question9B(Stack<int> stk, int num) //O(n)
        {
            bool con = false;
            
            if (!stk.IsEmpty())
            {
                con = stk.Pop() == num || Question9B(stk, num);
            }

            return con;
        }

        public static bool Question10B(Stack<int> stk1, Stack<int> stk2)
        {
            bool con = true;

            if (!stk1.IsEmpty() && !stk2.IsEmpty())
            {
                con = stk1.Pop() == stk2.Pop() && Question10B(stk1, stk2);
            }

            if (!(stk1.IsEmpty() && stk2.IsEmpty()))
            {
                con = false;
            }

            return con;
        }

        public static void Question11(Stack<int> stk)
        {
            int val1, val2;
            int incCount = 0, decCount = 0;

            while (!stk.IsEmpty())
            {
                val1 = stk.Pop();
                if (!stk.IsEmpty())
                {
                    val2 = stk.Top();
                    if (val1 > val2)
                    {
                        incCount++;
                    }
                    else if (val1 < val2)
                    {
                        decCount++;
                    }
                }
            }

            if (incCount > decCount)
            {
                Console.WriteLine("There were more numbers in the increasing part of the stack.");
            }
            else if (decCount > incCount)
            {
                Console.WriteLine("There were more numbers in the decreasing part of the stack.");
            }
            else
            {
                Console.WriteLine("The amount of numbers in the increasing part of the stack and in the decreasing part of the stack is the same.");
            }
        }

        public static int Question15A(Stack<int> stk)
        {
            int min = stk.Top();
            int val = stk.Top();
            Stack<int> temp = CopyStack(stk);

            while (!temp.IsEmpty())
            {
                val = temp.Pop();

                if (val <= min && !temp.IsEmpty())
                {
                    min = temp.Top();
                }
            }

            return min;
        }

        public static void Question15B(Stack<int> stk)
        {
            Stack<int> copy = CopyStack(stk);
            Stack<int> temp = new Stack<int>();
            int min;

            while (!stk.IsEmpty())
            {
                min = Question15A(stk);
                temp = CopyStack(copy);
                //
            }
            //TODO: the rest of this function, and the rest of the questions
        }

        public static void Question16(string str)
        {
            Stack<char> origin = new Stack<char>();
            Stack<char> temp = new Stack<char>();
            Stack<char> finish = new Stack<char>();
            string result = "";

            for (int i = str.Length - 1; i >= 0; i--)
            {
                origin.Push(str[i]);
            }

            while (!origin.IsEmpty())
            {
                for (int i = 0; i < 5 && !origin.IsEmpty(); i++)
                {
                    finish.Push(origin.Pop());
                }
                while (!temp.IsEmpty())
                {
                    finish.Push(temp.Pop());
                }
                while (!finish.IsEmpty())
                {
                    temp.Push(finish.Pop());
                }
            }

            while (!temp.IsEmpty())
            {
                finish.Push(temp.Pop());
            }

            while (!finish.IsEmpty())
            {
                result += finish.Pop();
            }

            Console.WriteLine(result);
        }
    }
}
