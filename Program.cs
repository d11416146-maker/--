namespace test_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            hanoi(3, from: 'A', to: 'C', aux: 'B');

            void hanoi(int n, char from, char to, char aux)
            {
                if (n == 1)
                {
                    Console.WriteLine($"移動圓盤{n}從{from}到{aux}");
                    return;
                }
                else
                {
                    //1
                    hanoi(n - 1, from: from, to: aux, aux: to);
                    //2
                    Console.WriteLine($"移動圓盤{n}從{from}到{aux}");
                    //3
                    hanoi(n - 1, from: aux, to: to, aux: from);
                }
            }
        }

    }

}
