using System;
using MatrixLibrary;

namespace MatrixTests
{
    public class MatrixTests
    {
        private static int passedTests = 0;
        private static int failedTests = 0;

        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ТЕСТУВАННЯ КЛАСУ Matrix3x3\n");

            TestConstructors();
            TestIndexer();
            TestAddition();
            TestSubtraction();
            TestMultiplication();
            TestScalarMultiplication();
            TestTranspose();
            TestDeterminant();
            TestEquality();
            TestComparison();
            TestTrueFalse();
            TestTypeConversion();

            Console.WriteLine($"РЕЗУЛЬТАТИ ТЕСТУВАННЯ:");
            Console.WriteLine($"Пройдено: {passedTests}");
            Console.WriteLine($"Провалено: {failedTests}");
            Console.WriteLine($"Всього: {passedTests + failedTests}");

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        #region Допоміжні методи

        static void Assert(bool condition, string testName)
        {
            if (condition)
            {
                Console.WriteLine($"✓ {testName}");
                passedTests++;
            }
            else
            {
                Console.WriteLine($"✗ {testName}");
                failedTests++;
            }
        }

        static void TestSection(string name)
        {
            Console.WriteLine($"\n{name}");
            Console.WriteLine(new string('─', name.Length));
        }

        #endregion

        #region Тести

        static void TestConstructors()
        {
            TestSection("ТЕСТ: Конструктори");

            Matrix3x3 m1 = new Matrix3x3();
            bool allZeros = true;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (m1[i, j] != 0) allZeros = false;
            Assert(allZeros, "Конструктор за замовчуванням створює нульову матрицю");

            Matrix3x3 m2 = new Matrix3x3(5);
            Assert(m2[0, 0] == 5 && m2[1, 1] == 5 && m2[2, 2] == 5 &&
                   m2[0, 1] == 0 && m2[1, 2] == 0,
                   "Конструктор з параметром створює діагональну матрицю");

            int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            Matrix3x3 m3 = new Matrix3x3(arr);
            Assert(m3[0, 0] == 1 && m3[1, 1] == 5 && m3[2, 2] == 9,
                   "Конструктор з масивом правильно копіює елементи");

            Matrix3x3 m4 = new Matrix3x3(m3);
            Assert(m4[0, 0] == 1 && m4[1, 1] == 5 && m4[2, 2] == 9,
                   "Конструктор копіювання працює коректно");
        }

        static void TestIndexer()
        {
            TestSection("ТЕСТ: Індексатор");

            int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            Matrix3x3 m = new Matrix3x3(arr);

            Assert(m[0, 0] == 1, "Читання елемента [0,0]");
            Assert(m[1, 1] == 5, "Читання елемента [1,1]");
            Assert(m[2, 2] == 9, "Читання елемента [2,2]");

            m[1, 1] = 100;
            Assert(m[1, 1] == 100, "Запис елемента [1,1]");
        }

        static void TestAddition()
        {
            TestSection("ТЕСТ: Додавання матриць");

            int[,] arr1 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int[,] arr2 = { { 9, 8, 7 }, { 6, 5, 4 }, { 3, 2, 1 } };
            Matrix3x3 m1 = new Matrix3x3(arr1);
            Matrix3x3 m2 = new Matrix3x3(arr2);

            Matrix3x3 sum = m1 + m2;
            Assert(sum[0, 0] == 10 && sum[1, 1] == 10 && sum[2, 2] == 10,
                   "Додавання матриць (діагональні елементи)");
            Assert(sum[0, 1] == 10 && sum[1, 0] == 10,
                   "Додавання матриць (недіагональні елементи)");
        }

        static void TestSubtraction()
        {
            TestSection("ТЕСТ: Віднімання матриць");

            int[,] arr1 = { { 5, 6, 7 }, { 8, 9, 10 }, { 11, 12, 13 } };
            int[,] arr2 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            Matrix3x3 m1 = new Matrix3x3(arr1);
            Matrix3x3 m2 = new Matrix3x3(arr2);

            Matrix3x3 diff = m1 - m2;
            Assert(diff[0, 0] == 4 && diff[1, 1] == 4 && diff[2, 2] == 4,
                   "Віднімання матриць");
        }

        static void TestMultiplication()
        {
            TestSection("ТЕСТ: Множення матриць");

            int[,] arr1 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
            int[,] arr2 = { { 2, 3, 4 }, { 5, 6, 7 }, { 8, 9, 10 } };
            Matrix3x3 identity = new Matrix3x3(arr1);
            Matrix3x3 m = new Matrix3x3(arr2);

            Matrix3x3 product = identity * m;
            Assert(product[0, 0] == 2 && product[1, 1] == 6 && product[2, 2] == 10,
                   "Множення на одиничну матрицю");

            int[,] arr3 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int[,] arr4 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
            Matrix3x3 m1 = new Matrix3x3(arr3);
            Matrix3x3 m2 = new Matrix3x3(arr4);
            Matrix3x3 result = m1 * m2;
            Assert(result[0, 0] == 1 && result[1, 1] == 5 && result[2, 2] == 9,
                   "Загальне множення матриць");
        }

        static void TestScalarMultiplication()
        {
            TestSection("ТЕСТ: Множення на число");

            int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            Matrix3x3 m = new Matrix3x3(arr);

            Matrix3x3 scaled1 = m * 2;
            Assert(scaled1[0, 0] == 2 && scaled1[1, 1] == 10 && scaled1[2, 2] == 18,
                   "Множення матриці на число справа");

            Matrix3x3 scaled2 = 3 * m;
            Assert(scaled2[0, 0] == 3 && scaled2[1, 1] == 15 && scaled2[2, 2] == 27,
                   "Множення матриці на число зліва");
        }

        static void TestTranspose()
        {
            TestSection("ТЕСТ: Транспонування");

            int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            Matrix3x3 m = new Matrix3x3(arr);
            Matrix3x3 t = !m;

            Assert(t[0, 0] == 1 && t[0, 1] == 4 && t[0, 2] == 7,
                   "Транспонування рядок 0");
            Assert(t[1, 0] == 2 && t[1, 1] == 5 && t[1, 2] == 8,
                   "Транспонування рядок 1");
            Assert(t[2, 0] == 3 && t[2, 1] == 6 && t[2, 2] == 9,
                   "Транспонування рядок 2");

            Matrix3x3 tt = !t;
            Assert(tt[0, 0] == m[0, 0] && tt[1, 1] == m[1, 1] && tt[2, 2] == m[2, 2],
                   "Подвійне транспонування повертає оригінал");
        }

        static void TestDeterminant()
        {
            TestSection("ТЕСТ: Визначник");

            int[,] arr1 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
            Matrix3x3 identity = new Matrix3x3(arr1);
            Assert((~identity) == 1, "Визначник одиничної матриці = 1");

            int[,] arr2 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            Matrix3x3 singular = new Matrix3x3(arr2);
            Assert((~singular) == 0, "Визначник виродженої матриці = 0");

            int[,] arr3 = { { 1, 2, 3 }, { 0, 1, 4 }, { 5, 6, 0 } };
            Matrix3x3 regular = new Matrix3x3(arr3);
            int det = ~regular;
            Assert(det == 1, "Визначник звичайної матриці");

            Assert(regular.Determinant == det, "Властивість Determinant");
        }

        static void TestEquality()
        {
            TestSection("ТЕСТ: Порівняння на рівність");

            int[,] arr1 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int[,] arr2 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int[,] arr3 = { { 9, 8, 7 }, { 6, 5, 4 }, { 3, 2, 1 } };

            Matrix3x3 m1 = new Matrix3x3(arr1);
            Matrix3x3 m2 = new Matrix3x3(arr2);
            Matrix3x3 m3 = new Matrix3x3(arr3);

            Assert(m1 == m2, "Рівні матриці (==)");
            Assert(!(m1 != m2), "Рівні матриці (!=)");
            Assert(m1 != m3, "Нерівні матриці (!=)");
            Assert(!(m1 == m3), "Нерівні матриці (==)");
        }

        static void TestComparison()
        {
            TestSection("ТЕСТ: Порівняння за визначником");

            int[,] arr1 = { { 2, 0, 0 }, { 0, 2, 0 }, { 0, 0, 2 } };
            int[,] arr2 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };

            Matrix3x3 m1 = new Matrix3x3(arr1);
            Matrix3x3 m2 = new Matrix3x3(arr2);

            Assert(m1 > m2, "Порівняння > (8 > 1)");
            Assert(m2 < m1, "Порівняння < (1 < 8)");
            Assert(m1 >= m2, "Порівняння >= (8 >= 1)");
            Assert(m2 <= m1, "Порівняння <= (1 <= 8)");
            Assert(m1 >= m1, "Порівняння >= (рівні)");
            Assert(m1 <= m1, "Порівняння <= (рівні)");
        }

        static void TestTrueFalse()
        {
            TestSection("ТЕСТ: Операції true/false");

            int[,] arr1 = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            Matrix3x3 singular = new Matrix3x3(arr1);

            int[,] arr2 = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
            Matrix3x3 nonSingular = new Matrix3x3(arr2);

            bool singularIsTrue = false;
            if (singular)
                singularIsTrue = true;

            bool nonSingularIsTrue = false;
            if (nonSingular)
                nonSingularIsTrue = true;

            Assert(!singularIsTrue, "Вироджена матриця = false");
            Assert(nonSingularIsTrue, "Невироджена матриця = true");
        }

        static void TestTypeConversion()
        {
            TestSection("ТЕСТ: Приведення типів");

            Matrix3x3 m1 = 5;
            Assert(m1[0, 0] == 5 && m1[1, 1] == 5 && m1[2, 2] == 5 && m1[0, 1] == 0,
                   "Неявне приведення int -> Matrix3x3");

            int[,] arr = { { 2, 0, 0 }, { 0, 2, 0 }, { 0, 0, 2 } };
            Matrix3x3 m2 = new Matrix3x3(arr);
            int det = (int)m2;
            Assert(det == 8, "Явне приведення Matrix3x3 -> int");

            double detDouble = (double)m2;
            Assert(Math.Abs(detDouble - 8.0) < 0.001, "Явне приведення Matrix3x3 -> double");
        }

        #endregion
    }
}