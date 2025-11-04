namespace arrayS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = { 5, 8, 9, 25, -5 };
            int[] numRandom = new int[5];
            Random rnd = new Random();

            for (int i = 0; i < numRandom.Length; i++) {

                numRandom[i] = rnd.Next(50, 101);
            
            }
        }
    }
}
