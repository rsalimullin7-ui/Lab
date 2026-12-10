using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1
{
    internal class Methods
    {
        //1.1 Дробная часть
        public double fraction(double x)
        {
            int z = (int)x;
            return x - z;
        }

        //1.3 Букву в число
        public int charToNum(char x)
        {
            return x - '0';
        }

        //1.5 Двузначное
        public bool is2Digits(int x)
        {
            if (x < 0)
            {
                x = -x;
            }

            return x >= 10 && x <= 99;
        }


        //1.7 Диапазон
        public bool isDivisor(int a, int b, int num)
        {
            int min = a;
            int max = b;

            if (a > b)
            {
                min = b;
                max = a;
            }

            return num >= min && num <= max;
        }

        //1.9 Равенство
        public bool isEqual(int a, int b, int c)
        {
            return a == b && b == c;
        }

        //2.1 Модуль числа
        public int abs(int x)
        {
            if (x < 0)
            {
                return -x;
            }

            return x;
        }

        //2.3 Тридцать пять
        public bool is35(int x)
        {
            if (x % 3 == 0 && x % 5 == 0)
            {
                return false;
            }

            return x % 3 == 0 || x % 5 == 0;
        }

        //2.5 Тройной максимум
        public int max3(int x, int y, int z)
        {
            int max = x;

            if (y > max)
            {
                max = y;
            }

            if (z > max)
            {
                max = z;
            }

            return max;
        }

        //2.7 Двойная сумма
        public int sum2(int x, int y)
        {
            int sum = x + y;

            if (sum >= 10 && sum <= 19)
            {
                return 20;
            }

            return sum;
        }

        //2.9 День недели
        public string day(int x)
        {
            switch (x)
            {
                case 1: return "понедельник";
                case 2: return "вторник";
                case 3: return "среда";
                case 4: return "четверг";
                case 5: return "пятница";
                case 6: return "суббота";
                case 7: return "воскресенье";

                default: return "это не день недели";
            }
        }


        //3.1 Числа подряд
        public string listNums(int x)
        {
            string result = "";

            for (int i = 0; i <= x; i++)
            {
                result += i + " ";
            }

            return result;
        }


        //3.3 Четные числа
        public string chet(int x)
        {
            string result = "";

            for (int i = 0; i <= x; i += 2)
            {
                result += i + " ";
            }

            return result;
        }


        //3.5 Длина числа
        public int numLen(long x)
        {
            if (x == 0)
            {
                return 1;
            }

            if (x < 0)
            {
                x = -x;
            }

            int count = 0;

            while (x > 0)
            {
                count++;
                x = x / 10;
            }

            return count;
        }


        //3.7 Квадрат
        public void square(int x)
        {
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < x; j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }


        //3.9 Правый треугольник
        public void rightTriangle(int x)
        {
            for (int i = 1; i <= x; i++)
            {
                for (int j = 0; j < x - i; j++)
                {
                    Console.Write(" ");
                }

                for (int j = 0; j < i; j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
        }


        //4.1 Поиск первого значения
        public int findFirst(int[] arr, int x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    return i;
                }
            }

            return -1;
        }


        //4.3 Поиск максимального
        public int maxAbs(int[] arr)
        {
            int max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (abs(arr[i]) > abs(max))
                {
                    max = arr[i];
                }
            }

            return max;
        }



        //4.5 Добавление массива в массив
        public int[] add(int[] arr, int[] ins, int pos)
        {
            int[] result = new int[arr.Length + ins.Length];

            for (int i = 0; i < pos; i++)
            {
                result[i] = arr[i];
            }

            for (int i = 0; i < ins.Length; i++)
            {
                result[pos + i] = ins[i];
            }

            for (int i = pos; i < arr.Length; i++)
            {
                result[i + ins.Length] = arr[i];
            }

            return result;
        }


        //4.7 Возвратный реверс
        public int[] reverseBack(int[] arr)
        {
            int[] result = new int[arr.Length];

            for (int i = 0; i < arr.Length; i++)
            {
                result[i] = arr[arr.Length - 1 - i];
            }

            return result;
        }


        //4.9 Все вхождения
        public int[] findAll(int[] arr, int x)
        {
            int count = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    count++;
                }
            }

            int[] result = new int[count];

            int j = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x)
                {
                    result[j] = i;
                    j++;
                }
            }

            return result;
        }
    }
}
