using System;
using System.Text;

namespace MatrixLibrary
{
    public class Matrix3x3
    {
        private int[,] elements;

        #region Конструктори
        public Matrix3x3()
        {
            elements = new int[3, 3];
        }

        public Matrix3x3(int diagonalValue)
        {
            elements = new int[3, 3];
            for (int i = 0; i < 3; i++)
                elements[i, i] = diagonalValue;
        }

        public Matrix3x3(Matrix3x3 other)
        {
            elements = new int[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    elements[i, j] = other.elements[i, j];
        }

        public Matrix3x3(int[,] array)
        {
            if (array.GetLength(0) != 3 || array.GetLength(1) != 3)
                throw new ArgumentException("Масив повинен бути розміром 3x3");

            elements = new int[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    elements[i, j] = array[i, j];
        }

        #endregion

        #region Властивості та індексатор
        public int this[int row, int col]
        {
            get
            {
                if (row < 0 || row >= 3 || col < 0 || col >= 3)
                    throw new IndexOutOfRangeException("Індекси повинні бути в межах [0, 2]");
                return elements[row, col];
            }
            set
            {
                if (row < 0 || row >= 3 || col < 0 || col >= 3)
                    throw new IndexOutOfRangeException("Індекси повинні бути в межах [0, 2]");
                elements[row, col] = value;
            }
        }

        public int Determinant
        {
            get { return CalculateDeterminant(); }
        }

        #endregion

        #region Методи введення та виведення
        public void Input()
        {
            Console.WriteLine("Введіть елементи матриці 3x3:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Елемент [{i},{j}]: ");
                    while (!int.TryParse(Console.ReadLine(), out elements[i, j]))
                    {
                        Console.Write("Помилка! Введіть ціле число: ");
                    }
                }
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 3; i++)
            {
                sb.Append("| ");
                for (int j = 0; j < 3; j++)
                {
                    sb.Append($"{elements[i, j],6} ");
                }
                sb.AppendLine("|");
            }
            return sb.ToString();
        }

        #endregion

        #region Перевантаження арифметичних операцій

        public static Matrix3x3 operator +(Matrix3x3 a, Matrix3x3 b)
        {
            Matrix3x3 result = new Matrix3x3();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    result.elements[i, j] = a.elements[i, j] + b.elements[i, j];
            return result;
        }

        public static Matrix3x3 operator -(Matrix3x3 a, Matrix3x3 b)
        {
            Matrix3x3 result = new Matrix3x3();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    result.elements[i, j] = a.elements[i, j] - b.elements[i, j];
            return result;
        }

        public static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b)
        {
            Matrix3x3 result = new Matrix3x3();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    result.elements[i, j] = 0;
                    for (int k = 0; k < 3; k++)
                        result.elements[i, j] += a.elements[i, k] * b.elements[k, j];
                }
            }
            return result;
        }

        public static Matrix3x3 operator *(Matrix3x3 matrix, int scalar)
        {
            Matrix3x3 result = new Matrix3x3();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    result.elements[i, j] = matrix.elements[i, j] * scalar;
            return result;
        }

        public static Matrix3x3 operator *(int scalar, Matrix3x3 matrix)
        {
            return matrix * scalar;
        }

        public static int operator ~(Matrix3x3 matrix)
        {
            return matrix.CalculateDeterminant();
        }

        public static Matrix3x3 operator !(Matrix3x3 matrix)
        {
            Matrix3x3 result = new Matrix3x3();
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    result.elements[i, j] = matrix.elements[j, i];
            return result;
        }

        #endregion

        #region Перевантаження операцій порівняння

        public static bool operator ==(Matrix3x3 a, Matrix3x3 b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (a.elements[i, j] != b.elements[i, j])
                        return false;
            return true;
        }

        public static bool operator !=(Matrix3x3 a, Matrix3x3 b)
        {
            return !(a == b);
        }

        public static bool operator >(Matrix3x3 a, Matrix3x3 b)
        {
            return a.CalculateDeterminant() > b.CalculateDeterminant();
        }

        public static bool operator <(Matrix3x3 a, Matrix3x3 b)
        {
            return a.CalculateDeterminant() < b.CalculateDeterminant();
        }

        public static bool operator >=(Matrix3x3 a, Matrix3x3 b)
        {
            return a.CalculateDeterminant() >= b.CalculateDeterminant();
        }

        public static bool operator <=(Matrix3x3 a, Matrix3x3 b)
        {
            return a.CalculateDeterminant() <= b.CalculateDeterminant();
        }

        #endregion

        #region Перевантаження операцій true та false

        public static bool operator true(Matrix3x3 matrix)
        {
            return matrix.CalculateDeterminant() != 0;
        }

        public static bool operator false(Matrix3x3 matrix)
        {
            return matrix.CalculateDeterminant() == 0;
        }

        #endregion

        #region Приведення типів

        public static implicit operator Matrix3x3(int value)
        {
            return new Matrix3x3(value);
        }

        public static explicit operator int(Matrix3x3 matrix)
        {
            return matrix.CalculateDeterminant();
        }

        public static explicit operator double(Matrix3x3 matrix)
        {
            return (double)matrix.CalculateDeterminant();
        }

        #endregion

        #region Допоміжні методи

        private int CalculateDeterminant()
        {
            return elements[0, 0] * elements[1, 1] * elements[2, 2] +
                   elements[0, 1] * elements[1, 2] * elements[2, 0] +
                   elements[0, 2] * elements[1, 0] * elements[2, 1] -
                   elements[0, 2] * elements[1, 1] * elements[2, 0] -
                   elements[0, 1] * elements[1, 0] * elements[2, 2] -
                   elements[0, 0] * elements[1, 2] * elements[2, 1];
        }

        public override bool Equals(object obj)
        {
            if (obj is Matrix3x3 matrix)
                return this == matrix;
            return false;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    hash = hash * 31 + elements[i, j];
            return hash;
        }

        #endregion
    }
}