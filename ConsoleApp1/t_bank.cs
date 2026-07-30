//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace ConsoleApp1
//{
//    internal class t_bank
//    {
//        static void Main(string[] args)
//        {
//            int[] data = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
//            if (data[3] <= data[1])
//                Console.WriteLine(data[0]);
//            else
//            {
//                int amount = data[0];
//                for (int i = 0; i < data[3] - data[1]; i++)
//                    amount += data[2];
//                Console.WriteLine(amount);
//            }
//        }
//    }
//}
