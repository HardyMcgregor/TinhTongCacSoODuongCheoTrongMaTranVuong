using System;

class Program
{
    static void Main(string[] args)
    {
        // ===== Bước 1: Ma trận vuông có sẵn =====
        double[,] matrix1 =
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        Console.WriteLine("Ma trận có sẵn:");
        PrintMatrix(matrix1);
        double sum1 = SumMainDiagonal(matrix1);
        Console.WriteLine($"Tổng đường chéo chính = {sum1}");

        // ===== Bước 2: Người dùng nhập ma trận =====
        Console.Write("\nNhập kích thước ma trận vuông (n x n): ");
        int n = Convert.ToInt32(Console.ReadLine());

        double[,] matrix2 = new double[n, n];

        // Nhập giá trị cho ma trận
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"Nhập phần tử [{i},{j}]: ");
                matrix2[i, j] = Convert.ToDouble(Console.ReadLine());
            }
        }

        Console.WriteLine("\nMa trận vừa nhập:");
        PrintMatrix(matrix2);
        double sum2 = SumMainDiagonal(matrix2);
        Console.WriteLine($"Tổng đường chéo chính = {sum2}");
    }

    // Hàm tính tổng đường chéo chính
    static double SumMainDiagonal(double[,] matrix)
    {
        double sum = 0;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            sum += matrix[i, i]; // các phần tử [i][i]
        }
        return sum;
    }

    // Hàm in ma trận
    static void PrintMatrix(double[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
