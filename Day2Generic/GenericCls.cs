using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Generic
{

    internal class GenericCls<T>
    {
        public T My_Value { get; set; }
        public string Print()
        {
            return "value is " + My_Value;
        }
    }
}

