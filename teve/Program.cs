namespace teve
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<teve> tevek1 = FileManager.Readfile("teve.csv");

            foreach (teve teve in tevek1)
            {
                Console.WriteLine(teve);
            }
        }
    }
}
