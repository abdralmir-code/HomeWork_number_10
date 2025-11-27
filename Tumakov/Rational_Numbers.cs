using System;
namespace Tumakov
{
    internal class Rational_Numbers
    {
        public double numerator { get; set; }
        public double denominator { get; set; }
        public Rational_Numbers(double numerator, double denominator)
        {
            this.numerator = numerator;
            this.denominator = denominator;
        }
        public override string ToString()
        {
            return $"{numerator} / {denominator}";
        }
        // Сложение
        public static Rational_Numbers operator +(Rational_Numbers a, Rational_Numbers b)
        {
            if ((a.denominator is 0) || (b.denominator is 0))
            {
                throw new ArgumentException("Делить на ноль нельзя");
            }
            double denominator = a.denominator * b.denominator;
            double numeratorA = a.numerator * b.denominator;
            double numeratorB = a.denominator * b.numerator;
            double resultAddition = numeratorA + numeratorB;
            return new Rational_Numbers(resultAddition, denominator);
        }
        // Вычитание
        public static Rational_Numbers operator -(Rational_Numbers a, Rational_Numbers b)
        {
            if ((a.denominator is 0) || (b.denominator is 0))
            {
                throw new Exception("Делить на ноль нельзя");
            }
            double denominator = a.denominator * b.denominator;
            double numeratorA = a.numerator * b.denominator;
            double numeratorB = a.denominator * b.numerator;
            double resultSubtraction = numeratorA - numeratorB;
            return new Rational_Numbers(resultSubtraction, denominator);
        }
        // Умножение
        public static Rational_Numbers operator *(Rational_Numbers a, Rational_Numbers b)
        {
            if ((a.denominator is 0) || (b.denominator is 0))
            {
                throw new Exception("Делить на ноль нельзя");
            }
            return new Rational_Numbers(a.numerator * b.numerator, a.denominator * b.denominator);
        }
        // Деление
        public static Rational_Numbers operator /(Rational_Numbers a, Rational_Numbers b)
        {
            if ((a.denominator is 0) || (b.denominator is 0))
            {
                throw new Exception("Делить на ноль нельзя");
            }
            return new Rational_Numbers(a.numerator * b.denominator, a.denominator * b.numerator);
        }
        // %
        public static Rational_Numbers operator %(Rational_Numbers a, Rational_Numbers b)
        {
            if ((a.denominator is 0) || (b.denominator is 0))
            {
                throw new Exception("Делить на ноль нельзя");
            }
            double commonNumerator1 = a.numerator * b.denominator;
            double commonNumerator2 = a.numerator * b.denominator;
            double commonDenominator = a.denominator * b.denominator;
            double remainderNumerator = commonNumerator1 % commonNumerator2;
            return new Rational_Numbers(remainderNumerator, commonDenominator);
        }
        // Привидение типов
        public static implicit operator float(Rational_Numbers a)
        {
            if (a.denominator == 0)
            {
                throw new Exception("Делить на ноль нельзя");
            }
            return (float)(a.numerator / a.denominator);
        }
        public static implicit operator int(Rational_Numbers r)
        {
            if (r.denominator == 0)
            {
                throw new Exception("Делить на ноль нельзя");
            }
            return (int)(r.numerator / r.denominator);
        }
        // ++
        public static Rational_Numbers operator ++(Rational_Numbers a)
        {
            return new Rational_Numbers(a.numerator + a.denominator, a.denominator);
        }
        // --
        public static Rational_Numbers operator --(Rational_Numbers a)
        {
            return new Rational_Numbers(a.numerator - a.denominator, a.denominator);
        }
        // Сравнение
        public static bool operator >(Rational_Numbers a, Rational_Numbers b)
        {
            return a.numerator * b.denominator > b.numerator * a.denominator;
        }
        public static bool operator <(Rational_Numbers a, Rational_Numbers b)
        {
            return a.numerator * b.denominator < b.numerator * a.denominator;
        }
        public static bool operator >=(Rational_Numbers a, Rational_Numbers b)
        {
            return a.numerator * b.denominator >= b.numerator * a.denominator;
        }
        public static bool operator <=(Rational_Numbers a, Rational_Numbers b)
        {
            return a.numerator * b.denominator <= b.numerator * a.denominator;
        }
        // Сравнение на равенство
        public static bool operator ==(Rational_Numbers a, Rational_Numbers b)
        {
            if (a.numerator == b.numerator && (a.denominator == b.denominator))
            {
                Console.WriteLine("Числа равны");
            }
            return a.numerator * b.denominator == b.numerator * a.denominator;
        }
        public static bool operator !=(Rational_Numbers a, Rational_Numbers b)
        {
            return !(a == b);
        }
        
    }
    } 

