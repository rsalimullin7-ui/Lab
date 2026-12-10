
using Lab1;
using System;

namespace Lab_1
{
    class Program
    {
        static void Main()
        {
            Methods p = new Methods();

            //// 1.1
            //Console.WriteLine("Задание 1.1");
            //Console.Write("Введите число: ");

            //double x = double.Parse(Console.ReadLine());

            //double result = p.fraction(x);

            //Console.WriteLine("Дробная часть: " + result);

            //// 1.3
            //Console.WriteLine("Задание 1.3");
            //Console.Write("Введите цифру: ");

            //char d = Convert.ToChar(Console.ReadLine());

            //Console.WriteLine("Результат: " + p.charToNum(d));

            //// 1.5 Двузначное
            //Console.WriteLine("Задание 1.5");
            //Console.Write("Введите число: ");

            //int n = int.Parse(Console.ReadLine());

            //Console.WriteLine("Результат: " + p.is2Digits(n));

            //// 1.7 Диапазон
            //Console.WriteLine("Задание 1.7");

            //Console.Write("Введите первое число: ");
            //int a = int.Parse(Console.ReadLine());

            //Console.Write("Введите второе число: ");
            //int b = int.Parse(Console.ReadLine());

            //Console.Write("Введите проверяемое число: ");
            //int num = int.Parse(Console.ReadLine());

            //Console.WriteLine("Результат: " + p.isDivisor(a, b, num));


            //1.9 
            //Console.WriteLine("Задание 1.9");

            //Console.Write("Введите первое число: ");
            //int a = int.Parse(Console.ReadLine());

            //Console.Write("Введите второе число: ");
            //int b = int.Parse(Console.ReadLine());

            //Console.Write("Введите третье число: ");
            //int c = int.Parse(Console.ReadLine());

            //Console.WriteLine("Результат: " + p.isEqual(a, b, c));

            ////2.1
            //Console.WriteLine("Задание 2.1");
            //Console.Write("Введите число: ");
            //int a = int.Parse(Console.ReadLine());
            //Console.WriteLine("Результат: " + p.abs(a));


            ////2.3
            //Console.WriteLine("Задание 2.3");
            //Console.Write("Введите число: ");
            //int b = int.Parse(Console.ReadLine());
            //Console.WriteLine("Результат: " + p.is35(b));


            ////2.5
            //Console.WriteLine("Задание 2.5");
            //Console.Write("Введите первое число: ");
            //int c = int.Parse(Console.ReadLine());

            //Console.Write("Введите второе число: ");
            //int d = int.Parse(Console.ReadLine());

            //Console.Write("Введите третье число: ");
            //int e = int.Parse(Console.ReadLine());

            //Console.WriteLine("Максимум: " + p.max3(c, d, e));


            ////2.7
            //Console.WriteLine("Задание 2.7");
            //Console.Write("Введите первое число: ");
            //int f = int.Parse(Console.ReadLine());

            //Console.Write("Введите второе число: ");
            //int g = int.Parse(Console.ReadLine());

            //Console.WriteLine("Результат: " + p.sum2(f, g));


            ////2.9
            //Console.WriteLine("Задание 2.9");
            //Console.Write("Введите номер дня недели: ");
            //int h = int.Parse(Console.ReadLine());

            //Console.WriteLine("Результат: " + p.day(h));

            ////3.1
            //Console.WriteLine("Задание 3.1");
            //Console.Write("Введите число: ");
            //int a = int.Parse(Console.ReadLine());
            //Console.WriteLine(p.listNums(a));

            ////3.3
            //Console.WriteLine("Задание 3.3");
            //Console.Write("Введите число: ");
            //int b = int.Parse(Console.ReadLine());
            //Console.WriteLine(p.chet(b));

            ////3.5
            //Console.WriteLine("Задание 3.5");
            //Console.Write("Введите число: ");
            //long c = long.Parse(Console.ReadLine());
            //Console.WriteLine("Количество цифр: " + p.numLen(c));

            ////3.7
            //Console.WriteLine("Задание 3.7");
            //Console.Write("Введите размер квадрата: ");
            //int d = int.Parse(Console.ReadLine());
            //p.square(d);

            ////3.9
            //Console.WriteLine("Задание 3.9");
            //Console.Write("Введите высоту треугольника: ");
            //int e = int.Parse(Console.ReadLine());
            //p.rightTriangle(e);

            //4.1
            Console.WriteLine("4.1");

            int[] arr1 = { 1, 2, 3, 4, 2, 2, 5 };

            Console.WriteLine("Массив: " + string.Join(", ", arr1));
            Console.WriteLine("Искомое число: 2");
            Console.WriteLine("Индекс: " + p.findFirst(arr1, 2));

            Console.WriteLine();


            // 4.3 
            Console.WriteLine("4.3");

            int[] arr2 = { 1, -2, -7, 4, 2, 2, 5 };

            Console.WriteLine("Массив: " + string.Join(", ", arr2));
            Console.WriteLine("Результат: " + p.maxAbs(arr2));

            Console.WriteLine();


            // 4.5 
            Console.WriteLine("4.5");

            int[] arr3 = { 1, 2, 3, 4, 5 };
            int[] ins = { 7, 8, 9 };

            int[] result1 = p.add(arr3, ins, 3);

            Console.WriteLine("Первый массив: " + string.Join(", ", arr3));
            Console.WriteLine("Второй массив: " + string.Join(", ", ins));
            Console.WriteLine("Результат: " + string.Join(", ", result1));

            Console.WriteLine();


            // 4.7 
            Console.WriteLine("4.7");

            int[] arr4 = { 1, 2, 3, 4, 5 };

            int[] result2 = p.reverseBack(arr4);

            Console.WriteLine("Исходный массив: " + string.Join(", ", arr4));
            Console.WriteLine("Обратный массив: " + string.Join(", ", result2));

            Console.WriteLine();


            // 4.9
            Console.WriteLine("4.9");

            int[] arr5 = { 1, 2, 3, 8, 2, 2, 9 };

            int[] result3 = p.findAll(arr5, 2);

            Console.WriteLine("Массив: " + string.Join(", ", arr5));
            Console.WriteLine("Индексы числа 2: " + string.Join(", ", result3));





        }
    }
}
