/*
Viết chương trình C# thực hiện các công việc sau (mỗi chức năng xây dựng thành một hàm):
a) Nhập một mảng n số nguyên từ bàn phím.
b) In các phần tử của mảng lên màn hình.
c) Trả về phần tử lớn nhất của mảng.
d) Trả về kiểu boolean kiểm tra mảng đã được sắp xếp tăng dần chưa.
e) Sắp xếp mảng theo thứ tự tăng dần.
f) Tách mảng thành 2 mảng con: một mảng chứa các phần tử chẵn, mảng còn lại chứa các phần tử lẻ.
*/
using System;

namespace Bai4
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] a;
            int n;

            // a) Nhap mang
            a = NhapMang(out n);

            // b) Xuat mang
            Console.WriteLine("Mang vua nhap:");
            XuatMang(a);

            // c) Phan tu lon nhat
            Console.WriteLine("Phan tu lon nhat cua mang: {0}", TimMax(a));

            // d) Kiem tra mang tang dan
            if (KiemTraTangDan(a))
                Console.WriteLine("Mang da duoc sap xep tang dan.");
            else
                Console.WriteLine("Mang chua duoc sap xep tang dan.");

            // e) Sap xep mang tang dan
            SapXepTangDan(a);
            Console.WriteLine("Mang sau khi sap xep tang dan:");
            XuatMang(a);

            // f) Tach mang chan va le
            TachChanLe(a, out int[] chan, out int[] le);

            Console.WriteLine("Mang chan:");
            XuatMang(chan);

            Console.WriteLine("Mang le:");
            XuatMang(le);
        }

        // a) Nhap mang
        static int[] NhapMang(out int n)
        {
            Console.Write("Nhap so phan tu n: ");
            n = int.Parse(Console.ReadLine());

            int[] a = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("a[{0}] = ", i);
                a[i] = int.Parse(Console.ReadLine());
            }
            return a;
        }

        // b) Xuat mang
        static void XuatMang(int[] a)
        {
            foreach (int x in a)
                Console.Write(x + " ");
            Console.WriteLine();
        }

        // c) Tim phan tu lon nhat
        static int TimMax(int[] a)
        {
            int max = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i] > max)
                    max = a[i];
            }
            return max;
        }

        // d) Kiem tra mang co tang dan khong
        static bool KiemTraTangDan(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                if (a[i] > a[i + 1])
                    return false;
            }
            return true;
        }

        // e) Sap xep mang tang dan
        static void SapXepTangDan(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[i] > a[j])
                    {
                        int temp = a[i];
                        a[i] = a[j];
                        a[j] = temp;
                    }
                }
            }
        }

        // f) Tach mang chan va le
        static void TachChanLe(int[] a, out int[] chan, out int[] le)
        {
            int demChan = 0, demLe = 0;

            foreach (int x in a)
            {
                if (x % 2 == 0) demChan++;
                else demLe++;
            }

            chan = new int[demChan];
            le = new int[demLe];

            int iChan = 0, iLe = 0;
            foreach (int x in a)
            {
                if (x % 2 == 0)
                    chan[iChan++] = x;
                else
                    le[iLe++] = x;
            }
        }
    }
}
