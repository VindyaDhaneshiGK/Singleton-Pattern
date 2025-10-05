namespace Singleton_Pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Database db1 = Database.GetInstance();
            Database db2 = Database.GetInstance();

            db1.Connect();
            Console.WriteLine(object.ReferenceEquals(db1, db2)); // Outputs: True
        }
    }
}
