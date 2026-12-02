namespace SolveChallenge1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///////////////////// 1
            Console.Write("Enter IS Number Of Small Carpets : ");
            int NumSamll = Convert.ToInt32(Console.ReadLine());

            /////////////////////// 2
            Console.Write("Enter IS Number Of Large Carpets : ");
            int NumLarge = Convert.ToInt32(Console.ReadLine());

            /////////////////// 3
            Console.WriteLine("Price Per Of Small Carpets : $25 ");
            Console.WriteLine("Price Per Of Large Carpets : $35 ");

            ///////////////// 4
            double Total = ((25 * NumSamll) + (35 * NumLarge));
            Console.WriteLine($"Cost : ${Total}");
            //////////// 5
            ///
            double Tax = ((25 * NumSamll) + (35 * NumLarge)) * 0.06;
            Console.WriteLine($"Tax : ${Tax}");

            ///////////// 6
            Console.WriteLine("=============================================");
            Console.WriteLine($"Total estmite : ${Tax + Total}");


        }
    }

}
