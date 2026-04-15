namespace ConsoleApp21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Main
            using var context = new AppDbContext();
            context.Database.EnsureCreated();

            Console.WriteLine("Database Created!");
            #endregion
        }
    }
}
