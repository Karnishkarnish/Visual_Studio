using System;

namespace Day2Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GenericCls<int> cls = new GenericCls<int>();
            cls.My_Value = 23;
            Console.WriteLine(cls.Print());

            GenericCls<float> clss = new GenericCls<float>();
            clss.My_Value = 22.8f;
            Console.WriteLine(clss.Print());

            GenericCls<string> clsss = new GenericCls<string>();
            clsss.My_Value = "Karnish";
            Console.WriteLine(clsss.Print());

            GenericCls<Employee> emp = new GenericCls<Employee>();
            emp.My_Value = new Employee { Id = 1, Name = "Karnish", Posting = "Manager" };
            Console.WriteLine(emp.Print());
        }
    }
    }

