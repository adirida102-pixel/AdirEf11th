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

            Queue<Time> times = new Queue<Time>();
            times.Insert(new Time(0, 21, 4));
            times.Insert(new Time(0, 54, 3));
            times.Insert(new Time(1, 17, 44));
            times.Insert(new Time(1, 33, 1));

            //Console.WriteLine(TwoSum(kuwewe, 7));
            //Console.WriteLine(Question2A(times));
            Question2B(times);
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

        public class Time
        {
            private int hour;
            private int minute;
            private int second;

            public Time(int hour, int minute, int second)
            {
                this.hour = hour;
                this.minute = minute;
                this.second = second;
            }

            public int GetHour()
            {
                return this.hour;
            }
            public int GetMinute()
            {
                return this.minute;
            }
            public int GetSecond()
            {
                return this.second;
            }

            public void SetHour(int hour)
            {
                this.hour = hour;
            }
            public void SetMinute(int minute)
            {
                this.minute = minute;
            }
            public void SetSecond(int second)
            {
                this.second = second;
            }

            public override string ToString()
            {
                return $"Hours: {this.GetHour()}, Minutes: {this.GetMinute()}, Seconds: {this.GetSecond()}";
            }
        }
        public static Time Question2A(Queue<Time> q)
        {
            Queue<Time> temp1 = new Queue<Time>(), temp2 = new Queue<Time>();
            Time first, last, result;
            int firstH, firstM, firstS, lastH, lastM, lastS, resultH, resultM, resultS;
            Time val;

            while (!q.IsEmpty())
            {
                val = q.Remove();
                temp1.Insert(val);
                temp2.Insert(val);
            }
            while (!temp2.IsEmpty())
            {
                val = temp2.Remove();
                q.Insert(val);
            }

            firstH = temp1.Head().GetHour();
            firstM = temp1.Head().GetMinute();
            firstS = temp1.Head().GetSecond();
            first = new Time(firstH, firstM, firstS);

            lastH = temp1.Head().GetHour();
            lastM = temp1.Head().GetMinute();
            lastS = temp1.Head().GetSecond();
            while (!temp1.IsEmpty())
            {
                lastH = temp1.Head().GetHour();
                lastM = temp1.Head().GetMinute();
                lastS = temp1.Head().GetSecond();
                temp1.Remove();
            }
            last = new Time(lastH, lastM, lastS);

            resultH = lastH - firstH;
            resultM = lastM - firstM;
            resultS = lastS - firstS;
            if (resultS < 0)
            {
                resultS += 60;
                resultM--;
            }
            if (resultM < 0)
            {
                resultM += 60;
                resultH--;
            }
            result = new Time(resultH, resultM, resultS);

            return result;
        } //O(n), there are only normal loops.
        public static int ConvertTime(Time time)
        {
            int secs = time.GetHour() * 3600 + time.GetMinute() * 60 + time.GetSecond();
            return secs;
        }
        public static void Question2B(Queue<Time> q)
        {
            Queue<Time> q2 = new Queue<Time>();
            Time t1, t2;
            int place = 1, closestPlace = 1;
            int timeDiff = 0, minTime = 0;

            while (!q.IsEmpty())
            {
                t1 = new Time(q.Head().GetHour(), q.Head().GetMinute(), q.Head().GetSecond());
                q.Remove();
                if (!q.IsEmpty())
                {
                    t2 = new Time(q.Head().GetHour(), q.Head().GetMinute(), q.Head().GetSecond());
                    q2.Insert(t1);
                    q2.Insert(t2);
                    timeDiff = ConvertTime(Question2A(q2));

                    if (place == 1)
                    {
                        minTime = timeDiff;
                    }

                    if (timeDiff < minTime)
                    {
                        minTime = timeDiff;
                        closestPlace = place;
                    }
                    q2.Remove();
                    q2.Remove();
                }
                place++;
            }

            Console.WriteLine($"The two runners with the closest finish time difference are runners #{closestPlace} and #{closestPlace + 1}.");
        }
    }
}