using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdirEf11th
{
    public class QueuePractice
    {
        public static void QueuePractice_UT()
        {
            Queue<int> kuwewe = new Queue<int>();
            kuwewe.Insert(2);
            kuwewe.Insert(5);
            kuwewe.Insert(12);
            kuwewe.Insert(3);
            kuwewe.Insert(17);
            kuwewe.Insert(1);
            kuwewe.Insert(59);

            Console.WriteLine(TwoSum(kuwewe, 7));
        }

        public static bool TwoSum(Queue<int> q, int x)
        {
            Queue<int> temp = new Queue<int>();
            int val1 = q.Head(), val2 = q.Head();
            bool found = false;
            
            while (!q.IsEmpty() && !found)
            {
                val1 = q.Remove();
                while (!q.IsEmpty() && !found)
                {
                    val2 = q.Remove();
                    temp.Insert(val2);
                    if (val1 + val2 == x)
                    {
                        found = true;
                    }
                }
                while (!temp.IsEmpty())
                {
                    q.Insert(temp.Remove());
                }
                
            }

            return found;
        }
    }
}
