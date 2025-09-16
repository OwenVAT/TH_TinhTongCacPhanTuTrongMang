using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TinhTongCuaMang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] number = new int[5];
            number[0] = 5;
            number[1] = 2;
            number[2] = 3;
            number[3] = 4;
            number[4] = 5;
            Console.WriteLine("number[2]: " + number[2]);
            Console.WriteLine("number[3]: " + number[3]);
            int tong = 0;
            foreach (int i in number) 
            {
                tong= tong+i;
            } 
            Console.WriteLine("Tong cua mang number: " + tong);
        }
    }
}
