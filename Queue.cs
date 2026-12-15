using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdirEf11th
{
    public class Queue<T>
    {
        private Node<T> first;
        private Node<T> last;

        public Queue()
        {
            this.first = null;
            this.last = null;
        }

        public bool IsEmpty()
        {
            return this.first == null && this.last == null;
        }

        public T Head()
        {
            return this.first.GetValue();
        }

        public void Insert(T value)
        {
            if (this.IsEmpty())
            {
                this.first = new Node<T>(value);
                this.last = this.first;
            }
            else
            {
                this.last.SetNext(new Node<T>(value));
                this.last = this.last.GetNext();
            }
        }

        public T Remove()
        {
            Node<T> temp = this.first;
            this.first = temp.GetNext();
            temp.SetNext(null);
            if (this.first == null)
            {
                this.last = null;
            }
            return temp.GetValue();
        }

        public override string ToString()
        {
            string str = "[";
            Node<T> temp = this.first;
            if (temp != null)
            {
                while (temp.GetNext() != null)
                {
                    str += temp.GetValue().ToString() + ",";
                    temp = temp.GetNext();
                }
                str += temp.GetValue().ToString();
            }
            str += "]";
            return str;
        }
    }
}