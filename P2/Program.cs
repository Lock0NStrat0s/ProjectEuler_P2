namespace P2;

class Program
{
    static void Main(string[] args)
    {
        int first = 1;
        int second = 2;

        int max = 4000000;
        int sum = 0;
        int sumOfEvenValue = 0;

        while (sum <= max)
        {
            if (second % 2 == 0) sumOfEvenValue += second;
            
            sum = first + second;
            first = second;
            second = sum;
        }

        Console.WriteLine($"sum = {sumOfEvenValue}");
    }
}