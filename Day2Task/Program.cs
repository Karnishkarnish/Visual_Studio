using Day2Task;
using System;

namespace sample
{
    class Program
    {
        public static void Main(string[] args)
        {
            var bis = new Product
            {
                Name = "Happy Happy",
                Des = "It is good product",
                Price = 20
            };
            Console.WriteLine("Product Details:\n" + bis.GetDetails());

            var pizza = new FoodDetails("Veggie Pizza", "Delicious cheese & veggies", 150,
                                        "Italian", "800");
            Console.WriteLine("\nFood Details:\n" + pizza.GetDetails());

            
        }
    }
}
