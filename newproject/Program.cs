using System.Diagnostics;
//Debug.WriteLine("Hello, World!");
/*string floor = "1";
int num_of_attendees = 11;
int add = int.Parse(floor) + num_of_attendees;
Console.WriteLine($"Total is {add}");*/
/*string[] vechiles = { "TN-36-ab-7973","TN-36-ab-7974", "TN-36-ab-7975" , "TN-36-ab-7976" };
for(int i = 0; i < vechiles.Length; i++)
{
    Debug.WriteLine(string.Format("vehicla num is {0}", vechiles[i]));
}*/
/*List<string> listofvehicels = new List<string>();
{ "tn-47","tn-36"};
listofvehicels.Add("TN-36-ab-7975");
listofvehicels.Add("TN-36-ab-7976");
listofvehicels.Add("TN-36-ab-7977");

   listofvehicels.Add("TN-36");
for (int i = 0; i < listofvehicels.Count; i++)
{
    Debug.WriteLine(string.Format("vehicla num is {0}", listofvehicels[i]));
}*/


class Program
{
   
    static void PrintFirstThreePrices(ref int limit)
    {
        List<int> list = new List<int>() { 100_000, 150_000, 200_000, 250_000 };
        int count = 0;
        foreach (var cost in list)
        {
            if (count > limit)
            {
                break;
              
            }
            else
            {
                Debug.WriteLine(string.Format("Price is {0} rupees", cost));
                Console.WriteLine("Price is {0}" + cost);
                count++;
            }
        }
    }
    static void Main()
    {
        int limit = 3;
        PrintFirstThreePrices(ref limit);
        Console.WriteLine("after method");
    }
}


        
