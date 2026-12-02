 1- الرقم ظهر ب الشكل ده لان الرمز c بيحول طريقة عرض الرقم الي تنسيق العملة 
 2-فائدته ان هة بينظم شكل عرض الارقام 
 3- namespace SolveChallenge1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            int y = 20;
            Console.WriteLine($"Equation : {x} + {y} = {x + y :f2}");


        }
    }

}
ال output هيطلع بردو زي ال c عشان حددت الخانات العشريه و مش هيضيف علامة $
