
namespace day2Collection
{
    class Program
    {
        internal record ProductRec(int Id, string Name, int price);

        static void Main(string[] args)
        {
            List<string> list = new List<string>();
            ProductRec cocc = new ProductRec(Id: 1, Name: "trending", price: 23);
            ProductRec soup = new ProductRec(Id: 2, Name: "soup", price: 50);
            ProductRec juice = new ProductRec(Id: 3, Name: "Apple_juice", price: 60);

            Stack<ProductRec> st = new Stack<ProductRec>();
            st.Push(cocc);
            st.Push(soup);
            Console.WriteLine("the last obj " + st.Pop().Name);

            Queue<ProductRec> que = new Queue<ProductRec>();
            que.Enqueue(cocc);
            que.Enqueue(soup);

            Console.WriteLine("The Last obj " + que.Dequeue().price);
            List<ProductRec> lis = new List<ProductRec>();
            lis.Add(cocc);
            lis.Add(soup);
            lis.Add(juice);
            foreach (ProductRec item in lis)
            {
                Console.WriteLine(item);
            }
        }
    }
}
