namespace EntranceTest;

static class Program
{

    static void Main(string[] args)
    {
        string[] input = Console.ReadLine()!.Split(' ');
        int n = input.Length;
    
        int[] nums = new int[n];
        for (int i = 0; i<n; i++)
        {
            nums[i] = int.Parse(input[i]);
        }

        (int, int[]?) result = CalculateMinMoves(nums);
        if (result.Item2 is null)
        {
            Console.WriteLine("Массив был пуст");
        }
        else
        {
            Console.WriteLine("Количество перемещений = " + result.Item1);
            Console.WriteLine("Перемещения:");
            int[] f_i = result.Item2;
            for (int i = 0; i < f_i.Length; i++)
            {
                if (f_i[i] < 0)
                {
                    Console.WriteLine($"Из позиции {(i + 1) % f_i.Length} в позицию {i} перейдёт {Math.Abs(f_i[i])} фишек");
                }
                else
                {
                    Console.WriteLine($"Из позиции {i} в позицию {(i + 1) % f_i.Length} перейдёт {f_i[i]} фишек");
                }
            }
        }
    }

    static (int, int[]?) CalculateMinMoves(int[] nums)
    {
        int n = nums.Length;
        if (n == 0) return (0,null);

        int total = nums.Sum();

        if (total % n != 0)
        {
            throw new Exception("Сумма фишек не делится на количество человек равномерно");
        }

        int avg = total / n;

        int[] m = new int[n];
        m[0] = 0;
        for (int i = 1; i < n; i++)
        {
            m[i] = m[i - 1] + (nums[i] - avg);
        }

        int[] sorted = new int[n];
        Array.Copy(m, 0, sorted, 0, n);
        Array.Sort(sorted);

        int median = sorted[n / 2];
        int moves = 0;
        int[] f_i = new int[n];
        for (int i = 0; i < n; i++)
        {
            f_i[i] = m[i] - median;
            moves += Math.Abs(m[i] - median);
        }

        return (moves, f_i);
    }
    
}