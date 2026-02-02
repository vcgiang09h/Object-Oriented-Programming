/*
Một loại vi trùng cứ sau mỗi giờ lại nhân đôi.
Hỏi ban đầu có n con vi trùng thì sau h giờ số lượng là bao nhiêu?

Input:
- Số lượng vi trùng ban đầu (con)
- Khoảng thời gian (giờ).

Output: Số lượng vi trùng sau khoảng thời gian đã cho.
*/
using System;

namespace Bai3_TinhViTrung
{
    class Program
    {
        static void Main(string[] args)
        {
            //Khai bao
            int n, h;

            //Input
            Console.Write("Nhap vao so luong vi trung ban dau: ");
            n = int.Parse(Console.ReadLine());

            Console.Write("Nhap vao thoi gian: ");
            h = int.Parse(Console.ReadLine());

            //Xu ly
            int soViTrung = n;
            for (int i = 1; i <= h; i++)
            {
                soViTrung *= 2;
            }

            //Output
            Console.WriteLine("So vi trung sau {0} gio la: {1} con", h, soViTrung);
            
        }
    }
}
