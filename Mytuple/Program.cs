namespace MyTupleTest{
    class program
    {
        static void Main(string[] args)
        {
            var tuple = GetTop3Value();
            Console.WriteLine("HelloWorld  \n"+tuple);
        }
        static ( int,string,float) GetTop3Value()
        {
            return (1, "karnish", 8.4f);
        }
    }
}
