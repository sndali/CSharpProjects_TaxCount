namespace C_Mantiksal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Kullanıcıdan string veri al ve integer veriye dönüştür.

            Console.Write("Lütfen birinci sayıyı giriniz: ");

            string input1 = Console.ReadLine();

            //  int number1 = int.Parse(input1);  \/ Birinci yol

            int number1 = Convert.ToInt32(input1); // İkinci yol / Convert kullanmak

            Console.Write("Lütfen ikinci sayıyı giriniz: ");

            string input2 = Console.ReadLine();

            int number2 = int.Parse(input2);

            int sum1 = (number1 + number2);


            Console.WriteLine(" Yazdığınız Sayıların toplamı: " + sum1);

        }
    }
}
