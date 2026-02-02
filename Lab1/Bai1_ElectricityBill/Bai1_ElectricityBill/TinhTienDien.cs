/*
Số kWh <= 100: 2000 đ/kWh
Từ kWh thứ 101 đến 150: 2500 đ/kWh
Từ kWh thứ 151 trở đi 3000 đ/kWh
Nếu số kWh tiêu thụ vượt quá 300 thì cộng thêm 10% tiền phải trả.
 */
using System;

namespace Bai1_ElectricityBill
{
    class TinhTienDien
    {
        //Khai bao cac hang
        const int Muc1 = 100, Muc2 = 150, Muc3 = 300;
        const int Gia1 = 2000, Gia2 = 2500, Gia3 = 3000;
        static void Main()
        {
            //Khai bao cac bien
            int sokWh = 0;
            double tien = 0;

            //Input
            Console.Write("Nhap vao so kWh: ");
            sokWh = int.Parse(Console.ReadLine());

            //Process
            if (sokWh <= Muc1)
            {
                tien = sokWh * Gia1;
            }else if(sokWh <= Muc2)
            {
                tien = Muc1 * Gia1 + (sokWh - Muc1) * Gia2;
            }else if(sokWh <= Muc3)
            {
                tien = Muc1 * Gia1 + (Muc2 - Muc1) * Gia2 + (sokWh - Muc2) * Gia3;
            }
            else
            {
                tien = (Muc1 * Gia1 + (Muc2 - Muc1) * Gia2 + (sokWh - Muc2) * Gia3) * 1.1;
            }

                //Output
                Console.WriteLine("So tien dien la: {0} VND", tien);
        }
    }
}
