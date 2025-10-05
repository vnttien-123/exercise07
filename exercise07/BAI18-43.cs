using System;
using System.Collections.Generic;
using System.Linq;

namespace MultidimensionalArraysExercises
{
    class Program
    {
        // ================== Bai 18 ==================
        static void Bai18()
        {
            int[,] matrix = new int[3, 3];
            Console.WriteLine("Bai 18: Nhap va in ma tran 3x3");
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Phan tu [{i},{j}] : ");
                    matrix[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Ma tran la:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(matrix[i, j]);
                    if (j < 2) Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // ================== Bai 19 ==================
        static void Bai19()
        {
            Console.Write("Nhap kich thuoc ma tran vuong (<5): ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];
            int[,] B = new int[n, n];
            int[,] C = new int[n, n];

            Console.WriteLine("Nhap ma tran A:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Nhap ma tran B:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    B[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Tong hai ma tran la:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    C[i, j] = A[i, j] + B[i, j];
                    Console.Write(C[i, j]);
                    if (j < n - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // ================== Bai 20 ==================
        static void Bai20()
        {
            Console.Write("Nhap kich thuoc ma tran vuong (<5): ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];
            int[,] B = new int[n, n];
            int[,] C = new int[n, n];

            Console.WriteLine("Nhap ma tran A:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Nhap ma tran B:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    B[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Hieu hai ma tran la:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    C[i, j] = A[i, j] - B[i, j];
                    Console.Write(C[i, j]);
                    if (j < n - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // ================== Bai 21 ==================
        static void Bai21()
        {
            Console.Write("Nhap kich thuoc ma tran vuong: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];
            int[,] B = new int[n, n];
            int[,] C = new int[n, n];

            Console.WriteLine("Nhap ma tran A:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Nhap ma tran B:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    B[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Tich hai ma tran la:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    C[i, j] = 0;
                    for (int k = 0; k < n; k++)
                        C[i, j] += A[i, k] * B[k, j];
                    Console.Write(C[i, j]);
                    if (j < n - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // ================== Bai 22 ==================
        static void Bai22()
        {
            Console.Write("Nhap so dong: ");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[,] A = new int[m, n];
            int[,] B = new int[n, m];

            Console.WriteLine("Nhap ma tran A:");
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            // Tinh chuyen vi
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    B[j, i] = A[i, j];

            Console.WriteLine("Ma tran chuyen vi la:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(B[i, j]);
                    if (j < m - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // ================== Bai 23 ==================
        static void Bai23()
        {
            Console.Write("Nhap kich thuoc ma tran vuong: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];
            int sum = 0;

            Console.WriteLine("Nhap ma tran:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                    if (i == j) sum += A[i, j]; // duong cheo phai
                }

            Console.WriteLine("Tong duong cheo phai la: " + sum);
        }

        // ================== Bai 24 ==================
        static void Bai24()
        {
            Console.Write("Nhap kich thuoc ma tran vuong: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];
            int sum = 0;

            Console.WriteLine("Nhap ma tran:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                    if (i + j == n - 1) sum += A[i, j]; // duong cheo trai
                }

            Console.WriteLine("Tong duong cheo trai la: " + sum);
        }

        // ================== Bai 25 ==================
        static void Bai25()
        {
            Console.Write("Nhap kich thuoc ma tran vuong: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];

            Console.WriteLine("Nhap ma tran:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Tong hang:");
            for (int i = 0; i < n; i++)
            {
                int sumRow = 0;
                for (int j = 0; j < n; j++) sumRow += A[i, j];
                Console.WriteLine($"Hang {i} = {sumRow}");
            }

            Console.WriteLine("Tong cot:");
            for (int j = 0; j < n; j++)
            {
                int sumCol = 0;
                for (int i = 0; i < n; i++) sumCol += A[i, j];
                Console.WriteLine($"Cot {j} = {sumCol}");
            }
        }

        // ================== Bai 26 ==================
        static void Bai26()
        {
            Console.Write("Nhap kich thuoc ma tran vuong: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];

            Console.WriteLine("Nhap ma tran:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Ma tran la:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(A[i, j]);
                    if (j < n - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("Lower triangular (set tren duong cheo thanh 0):");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i < j) Console.Write("0");
                    else Console.Write(A[i, j]);
                    if (j < n - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // ================== Bai 27 ==================
        static void Bai27()
        {
            Console.Write("Nhap kich thuoc ma tran vuong: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];

            Console.WriteLine("Nhap ma tran:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Ma tran la:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(A[i, j]);
                    if (j < n - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("Upper triangular (set duoi duong cheo thanh 0):");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i > j) Console.Write("0");
                    else Console.Write(A[i, j]);
                    if (j < n - 1) Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        // ================== Bai 28 ==================
        static void Bai28()
        {
            int[,] A = new int[3, 3];
            Console.WriteLine("Nhap ma tran 3x3:");

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Ma tran la:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(A[i, j]);
                    if (j < 2) Console.Write(" ");
                }
                Console.WriteLine();
            }

            int det = A[0, 0] * (A[1, 1] * A[2, 2] - A[1, 2] * A[2, 1])
                    - A[0, 1] * (A[1, 0] * A[2, 2] - A[1, 2] * A[2, 0])
                    + A[0, 2] * (A[1, 0] * A[2, 1] - A[1, 1] * A[2, 0]);

            Console.WriteLine("Dinh thuc la: " + det);
        }

        // ================== Bai 29 ==================
        static void Bai29()
        {
            Console.Write("Nhap so dong: ");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[,] A = new int[m, n];
            int zeroCount = 0;

            Console.WriteLine("Nhap ma tran:");
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                    if (A[i, j] == 0) zeroCount++;
                }

            int total = m * n;
            if (zeroCount > total / 2)
                Console.WriteLine("Day la ma tran thua (sparse matrix). So phan tu 0: " + zeroCount);
            else
                Console.WriteLine("Khong phai ma tran thua. So phan tu 0: " + zeroCount);
        }

        // ================== Bai 30 ==================
        static void Bai30()
        {
            Console.Write("Nhap so dong cua ma tran: ");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so cot cua ma tran: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[,] A = new int[m, n];
            int[,] B = new int[m, n];

            Console.WriteLine("Nhap ma tran A:");
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            Console.WriteLine("Nhap ma tran B:");
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    B[i, j] = Convert.ToInt32(Console.ReadLine());
                }

            bool equal = true;
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    if (A[i, j] != B[i, j]) equal = false;

            if (equal) Console.WriteLine("Hai ma tran giong nhau.");
            else Console.WriteLine("Hai ma tran khac nhau.");
        }

        // ================== Bai 31 ==================
        static void Bai31()
        {
            Console.Write("Nhap kich thuoc ma tran vuong: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[n, n];
            bool isIdentity = true;

            Console.WriteLine("Nhap ma tran:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                    if ((i == j && A[i, j] != 1) || (i != j && A[i, j] != 0))
                        isIdentity = false;
                }

            if (isIdentity) Console.WriteLine("Day la ma tran don vi.");
            else Console.WriteLine("Khong phai ma tran don vi.");
        }

        // ================== Bai 32 ==================
        static void Bai32()
        {
            Console.Write("Nhap so phan tu trong mang: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[n];

            Console.WriteLine("Nhap cac phan tu:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"arr[{i}] = ");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Cac gia tri le la:");
            for (int i = 0; i < n; i++)
                if (arr[i] % 2 != 0) Console.WriteLine(arr[i]);
        }

        // ================== Ham Main ==================
        static void Main(string[] args)
        {
            Console.WriteLine("Chon bai tap (18-41): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 18: Bai18(); break;
                case 19: Bai19(); break;
                case 20: Bai20(); break;
                case 21: Bai21(); break;
                case 22: Bai22(); break;
                case 23: Bai23(); break;
                case 24: Bai24(); break;
                case 25: Bai25(); break;
                case 26: Bai26(); break;
                case 27: Bai27(); break;
                case 28: Bai28(); break;
                case 29: Bai29(); break;
                case 30: Bai30(); break;
                case 31: Bai31(); break;
                case 32: Bai32(); break;

                // case 26 .. 41 se bo sung tiep
                default: Console.WriteLine("Chua co bai nay!"); break;
            }
        }
    }
}
