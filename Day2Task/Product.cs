using System;

namespace Day2Task
{
    internal class Product
    {
        public string Name { get; set; }
        public string Des { get; set; }
        public int Price { get; set; }

        public virtual string GetDetails()
        {
            return $"Name: {Name}\nDes: {Des}\nPrice: {Price}";
        }
    }


    }




