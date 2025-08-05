using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Task
{

    internal class FoodDetails : Product, Icalories
    {
        public string Cuisine { get; set; }
        public string Calories { get; set; }

        public string getCalories()
        {
            return Calories;
        }

        public FoodDetails(string name, string des, int price, string cuisine, String calories)
        {
            this.Name = name;
            this.Des = des;
            this.Price = price;
            this.Cuisine = cuisine;
            this.Calories = calories;
        }

        public override string GetDetails()
        {
            return base.GetDetails()
                + $"\nCuisine: {Cuisine}\nCalories: {Calories} kcal";
        }
    }
}



