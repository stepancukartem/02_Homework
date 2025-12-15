namespace _02_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
        }
        static void Task1()
        {
            int[] arr = { 1, 2, 3, 4, 5, 2, 3, 6, 8, 8 };

            int even = 0, odd = 0, unique = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0) even++;
                else odd++;

                bool isUnique = true;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (i != j && arr[i] == arr[j])
                    {
                        isUnique = false;
                        break;
                    }
                }
                if (isUnique) unique++;
            }

            Console.WriteLine($"Парних: {even}");
            Console.WriteLine($"Непарних: {odd}");
            Console.WriteLine($"Унікальних: {unique}");
        }
        static void Task2()
        {
            int[] arr = { 3, 7, 1, 9, 4, 6, 2 };

            Console.Write("Введіть число: ");
            int x = int.Parse(Console.ReadLine());

            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < x)
                    count++;
            }

            Console.WriteLine($"Кількість елементів менших за {x}: {count}");
        }
        static void Task3()
        {
            int[] A = new int[5];
            double[,] B = new double[3, 4];
            Random rnd = new Random();

            Console.WriteLine("Введіть 5 елементів масиву A:");
            for (int i = 0; i < A.Length; i++)
                A[i] = int.Parse(Console.ReadLine());

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                    B[i, j] = Math.Round(rnd.NextDouble() * 10, 2);

            Console.WriteLine("Масив A:");
            foreach (int x in A) Console.Write(x + " ");
            Console.WriteLine();

            Console.WriteLine("Масив B:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                    Console.Write($"{B[i, j],6}");
                Console.WriteLine();
            }

            double max = A[0], min = A[0], sum = 0, product = 1;

            foreach (int x in A)
            {
                if (x > max) max = x;
                if (x < min) min = x;
                sum += x;
                product *= x;
            }

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                {
                    if (B[i, j] > max) max = B[i, j];
                    if (B[i, j] < min) min = B[i, j];
                    sum += B[i, j];
                    product *= B[i, j];
                }

            int sumEvenA = 0;
            for (int i = 0; i < A.Length; i++)
                if (A[i] % 2 == 0) sumEvenA += A[i];

            double sumOddColsB = 0;
            for (int j = 1; j < 4; j += 2)
                for (int i = 0; i < 3; i++)
                    sumOddColsB += B[i, j];

            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Сума: {sum}");
            Console.WriteLine($"Добуток: {product}");
            Console.WriteLine($"Сума парних A: {sumEvenA}");
            Console.WriteLine($"Сума непарних стовпців B: {sumOddColsB}");
        }
        static void Task4()
        {
            int[,] arr = new int[5, 5];
            Random rnd = new Random();

            int min = 101, max = -101;
            int minPos = 0, maxPos = 0;

            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                {
                    arr[i, j] = rnd.Next(-100, 101);
                    Console.Write($"{arr[i, j],5}");

                    int pos = i * 5 + j;
                    if (arr[i, j] < min) { min = arr[i, j]; minPos = pos; }
                    if (arr[i, j] > max) { max = arr[i, j]; maxPos = pos; }
                }

            Console.WriteLine();

            int start = Math.Min(minPos, maxPos);
            int end = Math.Max(minPos, maxPos);

            int sum = 0;
            for (int i = start + 1; i < end; i++)
                sum += arr[i / 5, i % 5];

            Console.WriteLine($"Сума між min і max: {sum}");
        }
        static void Task5()
        {
            int[] arr = { 2, 7, 3, 10, 8, 4, 9 };

            int min = arr[0];
            for (int i = 1; i < arr.Length; i++)
                if (arr[i] < min) min = arr[i];

            int count = 0;
            for (int i = 0; i < arr.Length; i++)
                if (Math.Abs(arr[i] - min) == 5)
                    count++;

            Console.WriteLine($"Мінімум: {min}");
            Console.WriteLine($"Кількість елементів, що відрізняються на 5: {count}");
        }
    }
}
