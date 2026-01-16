namespace KontrollTöö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Mis ma kirjutab meetod");
            string meetod = Console.ReadLine();

            switch (meetod)
            {
                case "1":
                    Console.WriteLine("vaatan meetod");
                    esimene();
                    break;

                case "2":
                    Console.WriteLine("vaatan meetod");
                    teine();
                    break;

                case "3":
                    Console.WriteLine("vaatan meetod");
                    kolmas();
                    break;

                case "4":
                    Console.WriteLine("vaatan meetod");
                    nelias();
                    break;
            }
        }
        static void esimene()
        {
            Console.WriteLine("Sisesta püramilidi suurus");
            int i, j, l;
            l = Convert.ToInt32(Console.ReadLine());

            for (i = 0; i <= l; i++)
            {
                for (j = 1; j <= l - i; j++)
                {
                    Console.Write(" ");
                }
                for (j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
        }
        static void teine()
        {
            Console.WriteLine("Sisesta pikkus");
            int row = int.Parse(Console.ReadLine());
            Console.WriteLine("Sisesta laius");
            int col = int.Parse(Console.ReadLine());
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            int S = row * col;
            int P = 2 * (row + col);
            Console.WriteLine("Pindala on " + S);
            Console.WriteLine("Ümbermõõt on " + P);
        }
        static void kolmas()
        {
            Console.WriteLine("Millal discriminanti");
            Console.Write("Sisesta a väärtus ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Sisesta b väärtus ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Sisesta c väärtus ");
            double c = double.Parse(Console.ReadLine());

            double discriminanti = b * b - 4 * a * c;

            Console.WriteLine($"x1 = {(-b + Math.Sqrt(discriminanti)) / (2 * a)}, " + $"x2 = {(-b + Math.Sqrt(discriminanti)) / (2 * a)}");
        }
        static void nelias()
        {
            Console.Write("Sisesta a ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Sisesta b ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Sisesta c ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "+":
                    Console.WriteLine($"Tulemus: {a + b}");
                    break;
                case "-":
                    Console.WriteLine($"Tulemus: {a - b}");
                    break;
                case "*":
                    Console.WriteLine($"Tulemus: {a * b}");
                    break;
                case "/":
                    Console.WriteLine($"Tulemus: {a / b}");
                    break;
            }
        }
    }
}
