namespace Week4ChallengeLabs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SolveProblem1();
            SolveProblem2();
            SolveProblem3();

            Console.WriteLine("All problems solved. Press any key to exit.");
            Console.ReadKey();
        }

        static void SolveProblem1()
        {
            Console.WriteLine("=== Problem 1: If Number Contains 3 ===");
            Console.Write("Enter a positive integer: ");
            int number = int.Parse(Console.ReadLine());

            bool contains3 = IfNumberContains3(number);
            Console.WriteLine($"Does {number} contain digit 3? {contains3}");
            Console.WriteLine("========================================\n");
        }

        static bool IfNumberContains3(int n)
        {
            while (n > 0)
            {
                int digit = n % 10;
                if (digit == 3)
                    return true;
                n /= 10;
            }
            return false;
        }

        static void SolveProblem2()
        {
            Console.WriteLine("=== Problem 2: Divisible by 2 or 3 ===");
            Console.Write("Enter first integer: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter second integer: ");
            int b = int.Parse(Console.ReadLine());

            int result = DivisibleBy2Or3(a, b);
            Console.WriteLine($"Result: {result}");
            Console.WriteLine("========================================\n");
        }

        static int DivisibleBy2Or3(int a, int b)
        {
            if ((a % 2 == 0 || a % 3 == 0) && (b % 2 == 0 || b % 3 == 0))
                return a * b;
            else
                return a + b;
        }

        static void SolveProblem3()
        {
            Console.WriteLine("=== Problem 3: Reverse String In-Place ===");
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            char[] arr = input.ToCharArray();
            ReverseString(arr);

            Console.WriteLine("Reversed string: " + new string(arr));
            Console.WriteLine("========================================\n");
        }

        static void ReverseString(char[] s)
        {
            int left = 0;
            int right = s.Length - 1;
            while (left < right)
            {
                char temp = s[left];
                s[left] = s[right];
                s[right] = temp;
                left++;
                right--;
            }
        }
    }
}
