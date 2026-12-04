using System;

namespace LabLibrary
{
    public class Fraction
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        // Конструктор за замовчуванням: 0/1
        public Fraction()
        {
            Numerator = 0;
            Denominator = 1;
        }

        // Конструктор з одним параметром (ціле число n/1)
        public Fraction(int numerator)
        {
            Numerator = numerator;
            Denominator = 1;
        }

        // Конструктор з чисеником і знаменником
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменник не може дорівнювати нулю.");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            Numerator = numerator;
            Denominator = denominator;
            Reduce();
        }

        // Конструктор копіювання
        public Fraction(Fraction other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            Numerator = other.Numerator;
            Denominator = other.Denominator;
        }

        // Найбільший спільний дільник (алгоритм Евкліда)
        private static int Gcd(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }

        // Метод скорочення дробу
        public void Reduce()
        {
            int divisor = Gcd(Numerator, Denominator);
            Numerator /= divisor;
            Denominator /= divisor;
        }

        // Рядок виду "12/55"
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        // Унарні операції +, -
        public static Fraction operator +(Fraction f)
        {
            return new Fraction(f.Numerator, f.Denominator);
        }

        public static Fraction operator -(Fraction f)
        {
            return new Fraction(-f.Numerator, f.Denominator);
        }

        // Бінарні арифметичні операції +, -, *, /
        public static Fraction operator +(Fraction a, Fraction b)
        {
            int num = a.Numerator * b.Denominator + b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            int num = a.Numerator * b.Denominator - b.Numerator * a.Denominator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            int num = a.Numerator * b.Numerator;
            int den = a.Denominator * b.Denominator;
            return new Fraction(num, den);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException("Неможливо поділити на нульовий дріб.");

            int num = a.Numerator * b.Denominator;
            int den = a.Denominator * b.Numerator;
            return new Fraction(num, den);
        }

        // Оператори порівняння >, >=, <=, ==, !=
        public static bool operator >(Fraction a, Fraction b)
        {
            return a.Numerator * b.Denominator > b.Numerator * a.Denominator;
        }

        public static bool operator <(Fraction a, Fraction b)
        {
            return a.Numerator * b.Denominator < b.Numerator * a.Denominator;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return a.Numerator * b.Denominator >= b.Numerator * a.Denominator;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return a.Numerator * b.Denominator <= b.Numerator * a.Denominator;
        }

        public static bool operator ==(Fraction? a, Fraction? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Numerator * b.Denominator == b.Numerator * a.Denominator;
        }

        public static bool operator !=(Fraction? a, Fraction? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Fraction other) return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        // Приведення типу до double
        public static explicit operator double(Fraction f)
        {
            return (double)f.Numerator / f.Denominator;
        }
    }
}