/*
Viết chương trình nhập từ bàn phím hai số nguyên a, b và một ký tự ch.
Nếu:
- ch là "+" thì thực hiện phép tính a + b và in kết quả lên màn hình.
- ch là "–" thì thực hiện phép tính a - b và in kết quả lên màn hình.
- ch là "*" thì thực hiện phép tính a * b và in kết quả lên màn hình.
- ch là "/" thì thực hiện phép tính a / b và in kết quả lên màn hình. Lưu ý kiểm tra điều kiện của phép chia.
*/
using System;

namespace Bai2_Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            //Khai bao bien
            int a, b;
            char phepToan;
            double ketQua = 0;
            
            //Input
            Console.Write("Nhap vao so nguyen a: ");
            a = int.Parse(Console.ReadLine());

            Console.Write("Nhap vao so nguyen b: ");
            b = int.Parse(Console.ReadLine());

            Console.Write("Nhap vao phep toan (+, -, *, /): ");
            phepToan = char.Parse(Console.ReadLine());

            switch (phepToan)
            {
                case '+': Console.WriteLine("{0} + {1} = {2}", a, b, a + b);
                    break;
                case '-': Console.WriteLine("{0} - {1} = {2}", a, b, a - b);
                    break;
                case '*': Console.WriteLine("{0} * {1} = {2}", a, b, a * b);
                    break;
                case '/': if (b == 0)
                        Console.WriteLine("Khong chia duoc cho 0");
                    else Console.WriteLine("{0} / {1} = {2}", a, b, (double)a / b);
                    break;
                default: Console.WriteLine("Phep tinh khong dung");
                    break;
            }
        }
    }
}
