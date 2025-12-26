using System;
using System.Collections.Generic;

namespace SimpleStat
{
    class NumberData
    {
        // Attribute
        private List<int> numbers;

        // Constructor
        public NumberData(List<int> n)
        {
            numbers = n;
        }

        // ค่าเฉลี่ย
        public double Average()
        {
            int sum = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                sum += numbers[i];
            }
            return (double)sum / numbers.Count;
        }

        // ค่าสูงสุด
        public int Max()
        {
            int max = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > max)
                    max = numbers[i];
            }
            return max;
        }

        // ค่าต่ำสุด
        public int Min()
        {
            int min = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] < min)
                    min = numbers[i];
            }
            return min;
        }

        // ค่ากลางข้อมูล
        public double Median()
        {
            List<int> temp = new List<int>(numbers);
            temp.Sort();

            int count = temp.Count;
            if (count % 2 == 1)
                return temp[count / 2];
            else
                return (temp[count / 2 - 1] + temp[count / 2]) / 2.0;
        }

        // เรียงจากน้อยไปมาก
        public void ShowAscending()
        {
            List<int> temp = new List<int>(numbers);
            temp.Sort();

            for (int i = 0; i < temp.Count; i++)
                Console.Write(temp[i] + " ");
            Console.WriteLine();
        }

        // เรียงจากมากไปน้อย
        public void ShowDescending()
        {
            List<int> temp = new List<int>(numbers);
            temp.Sort();

            for (int i = temp.Count - 1; i >= 0; i--)
                Console.Write(temp[i] + " ");
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("กรุณาใส่ตัวเลข (คั่นด้วยช่องว่าง หรือ , ):");
                string input = Console.ReadLine();

                string[] data = input.Split(new char[] { ' ', ',' },
                                            StringSplitOptions.RemoveEmptyEntries);

                List<int> nums = new List<int>();
                bool correct = true;

                for (int i = 0; i < data.Length; i++)
                {
                    int value;
                    if (int.TryParse(data[i], out value))
                        nums.Add(value);
                    else
                    {
                        correct = false;
                        break;
                    }
                }

                if (!correct || nums.Count == 0)
                {
                    Console.WriteLine("❌ กรุณาใส่เฉพาะตัวเลข\n");
                    continue;
                }

                NumberData nd = new NumberData(nums);

                Console.WriteLine("\nผลลัพธ์");
                Console.WriteLine("ค่าเฉลี่ย = " + nd.Average());
                Console.WriteLine("ค่าสูงสุด = " + nd.Max());
                Console.WriteLine("ค่าต่ำสุด = " + nd.Min());
                Console.WriteLine("ค่ากลางข้อมูล = " + nd.Median());

                Console.WriteLine("\nเรียงจากน้อยไปมาก:");
                nd.ShowAscending();

                Console.WriteLine("เรียงจากมากไปน้อย:");
                nd.ShowDescending();

                break; // ใส่ค่าแค่ครั้งเดียว
            }
        }
    }
}
