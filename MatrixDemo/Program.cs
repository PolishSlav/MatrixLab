using System;
using MatrixLibrary;

namespace MatrixDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ДЕМОНСТРАЦІЯ РОБОТИ КЛАСУ Matrix3x3\n");

            try
            {
                Console.WriteLine("1. КОНСТРУКТОРИ");

                Matrix3x3 m1 = new Matrix3x3();
                Console.WriteLine("Нульова матриця (конструктор за замовчуванням):");
                Console.WriteLine(m1);

                Matrix3x3 m2 = new Matrix3x3(5);
                Console.WriteLine("Одинична матриця з 5 на діагоналі:");
                Console.WriteLine(m2);

                int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
                Matrix3x3 m3 = new Matrix3x3(arr);
                Console.WriteLine("Матриця з масиву:");
                Console.WriteLine(m3);

                Console.WriteLine("\n2. ВИКОРИСТАННЯ ІНДЕКСАТОРА");
                Console.WriteLine($"Елемент m3[1,1] = {m3[1, 1]}");
                m3[1, 1] = 100;
                Console.WriteLine("Після зміни m3[1,1] = 100:");
                Console.WriteLine(m3);
                m3[1, 1] = 5;

                Console.WriteLine("\n3. ДОДАВАННЯ МАТРИЦЬ (оператор +)");
                int[,] arr1 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
                int[,] arr2 = { { 9, 8, 7 }, { 6, 5, 4 }, { 3, 2, 1 } };
                Matrix3x3 ma = new Matrix3x3(arr1);
                Matrix3x3 mb = new Matrix3x3(arr2);

                Console.WriteLine("Матриця A:");
                Console.WriteLine(ma);
                Console.WriteLine("Матриця B:");
                Console.WriteLine(mb);

                Matrix3x3 sum = ma + mb;
                Console.WriteLine("A + B =");
                Console.WriteLine(sum);

                Console.WriteLine("\n4. ВІДНІМАННЯ МАТРИЦЬ (оператор -)");
                Matrix3x3 diff = ma - mb;
                Console.WriteLine("A - B =");
                Console.WriteLine(diff);

                Console.WriteLine("\n5. МНОЖЕННЯ МАТРИЦЬ (оператор *)");
                int[,] arr3 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
                int[,] arr4 = { { 2, 3, 4 }, { 5, 6, 7 }, { 8, 9, 10 } };
                Matrix3x3 identity = new Matrix3x3(arr3);
                Matrix3x3 mc = new Matrix3x3(arr4);

                Console.WriteLine("Одинична матриця:");
                Console.WriteLine(identity);
                Console.WriteLine("Матриця C:");
                Console.WriteLine(mc);

                Matrix3x3 product = identity * mc;
                Console.WriteLine("Одинична * C =");
                Console.WriteLine(product);

                Console.WriteLine("\n6. МНОЖЕННЯ НА ЧИСЛО");
                Console.WriteLine("Матриця C:");
                Console.WriteLine(mc);

                Matrix3x3 scaled = mc * 3;
                Console.WriteLine("C * 3 =");
                Console.WriteLine(scaled);

                Matrix3x3 scaled2 = 2 * mc;
                Console.WriteLine("2 * C =");
                Console.WriteLine(scaled2);

                Console.WriteLine("\n7. ТРАНСПОНУВАННЯ (оператор !)");
                Console.WriteLine("Матриця C:");
                Console.WriteLine(mc);

                Matrix3x3 transposed = !mc;
                Console.WriteLine("Транспонована C:");
                Console.WriteLine(transposed);

                // 8. Визначник (~)
                Console.WriteLine("\n8. ОБЧИСЛЕННЯ ВИЗНАЧНИКА (оператор ~)");
                int[,] arr5 = { { 1, 2, 3 }, { 0, 1, 4 }, { 5, 6, 0 } };
                Matrix3x3 md = new Matrix3x3(arr5);

                Console.WriteLine("Матриця D:");
                Console.WriteLine(md);

                int det = ~md;
                Console.WriteLine($"Визначник матриці D: det(D) = {det}");
                Console.WriteLine($"Через властивість: md.Determinant = {md.Determinant}");

                // 9. Операції порівняння
                Console.WriteLine("\n9. ОПЕРАЦІЇ ПОРІВНЯННЯ");
                int[,] arr6 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
                int[,] arr7 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
                Matrix3x3 me = new Matrix3x3(arr6);
                Matrix3x3 mf = new Matrix3x3(arr7);
                Matrix3x3 mg = new Matrix3x3(arr5);

                Console.WriteLine("Матриця E:");
                Console.WriteLine(me);
                Console.WriteLine("Матриця F:");
                Console.WriteLine(mf);
                Console.WriteLine("Матриця G:");
                Console.WriteLine(mg);

                Console.WriteLine($"\nE == F: {me == mf}");
                Console.WriteLine($"E != F: {me != mf}");
                Console.WriteLine($"E == G: {me == mg}");
                Console.WriteLine($"E != G: {me != mg}");

                Console.WriteLine($"\nПорівняння за визначником:");
                Console.WriteLine($"det(E) = {~me}, det(G) = {~mg}");
                Console.WriteLine($"E > G: {me > mg}");
                Console.WriteLine($"E < G: {me < mg}");
                Console.WriteLine($"E >= G: {me >= mg}");
                Console.WriteLine($"E <= G: {me <= mg}");

                Console.WriteLine("\n10. ОПЕРАЦІЇ TRUE ТА FALSE");
                int[,] arr8 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
                int[,] arr9 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
                Matrix3x3 singular = new Matrix3x3(arr8);
                Matrix3x3 nonSingular = new Matrix3x3(arr9);

                Console.WriteLine("Виро��жена матриця (det=0):");
                Console.WriteLine(singular);
                Console.WriteLine($"Визначник: {~singular}");

                Console.WriteLine("\nНевироджена матриця (det≠0):");
                Console.WriteLine(nonSingular);
                Console.WriteLine($"Визначник: {~nonSingular}");

                if (singular)
                    Console.WriteLine("\nВироджена матриця: true (невироджена)");
                else
                    Console.WriteLine("\nВироджена матриця: false (вироджена)");

                if (nonSingular)
                    Console.WriteLine("Невироджена матриця: true (невироджена)");
                else
                    Console.WriteLine("Невироджена матриця: false (вироджена)");

                Console.WriteLine("\n11. ПРИВЕДЕННЯ ТИПІВ");

                Console.WriteLine("Неявне приведення int -> Matrix3x3:");
                Matrix3x3 fromInt = 7;
                Console.WriteLine("Matrix3x3 fromInt = 7;");
                Console.WriteLine(fromInt);

                Console.WriteLine("Явне приведення Matrix3x3 -> int (визначник):");
                int[,] arr10 = { { 2, 1, 0 }, { 0, 3, 1 }, { 1, 0, 2 } };
                Matrix3x3 mh = new Matrix3x3(arr10);
                Console.WriteLine("Матриця H:");
                Console.WriteLine(mh);
                int detValue = (int)mh;
                Console.WriteLine($"int detValue = (int)mh; => {detValue}");

                double detDouble = (double)mh;
                Console.WriteLine($"double detDouble = (double)mh; => {detDouble}");

                Console.WriteLine("\n12. КОМПЛЕКСНИЙ ПРИКЛАД");
                int[,] a1 = { { 1, 2, 0 }, { 0, 1, 1 }, { 2, 0, 1 } };
                int[,] a2 = { { 1, 0, 1 }, { 0, 2, 0 }, { 1, 0, 1 } };
                Matrix3x3 mx = new Matrix3x3(a1);
                Matrix3x3 my = new Matrix3x3(a2);

                Console.WriteLine("Матриця X:");
                Console.WriteLine(mx);
                Console.WriteLine("Матриця Y:");
                Console.WriteLine(my);

                Matrix3x3 result = (mx + my) * 2;
                Console.WriteLine("(X + Y) * 2 =");
                Console.WriteLine(result);

                Matrix3x3 resultTransposed = !result;
                Console.WriteLine("Транспонована від (X + Y) * 2:");
                Console.WriteLine(resultTransposed);

                Console.WriteLine($"Визначник результату: {~result}");

                Console.WriteLine("\n13. ВВЕДЕННЯ МАТРИЦІ КОРИСТУВАЧЕМ");
                Console.Write("Бажаєте ввести власну матрицю? (y/n): ");
                string answer = Console.ReadLine();

                if (answer?.ToLower() == "y")
                {
                    Matrix3x3 userMatrix = new Matrix3x3();
                    userMatrix.Input();
                    Console.WriteLine("\nВаша матриця:");
                    Console.WriteLine(userMatrix);
                    Console.WriteLine($"Визначник: {~userMatrix}");
                    Console.WriteLine($"Транспонована:");
                    Console.WriteLine(!userMatrix);
                }

                Console.WriteLine("\nДЕМОНСТРАЦІЯ ЗАВЕРШЕНА");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nПомилка: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}