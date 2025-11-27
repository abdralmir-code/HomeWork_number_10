using System;
namespace Tumakov
{
    internal class Complex
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }
        public override string ToString()
        {
            return $"{Real} + {Imaginary}i";
        }
        public Complex(double real, double imaginary)
        {
            this.Real = real;
            this.Imaginary = imaginary;
        }
        // Сложение
        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }
        // Вычитание
        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }
        // Умножение
        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(a.Real * b.Real - a.Imaginary * b.Imaginary, a.Real * b.Imaginary + a.Imaginary * b.Real);
        }
        // Деление
        public static Complex operator /(Complex a, Complex b)
        {
            double conjugate = b.Real * b.Real + b.Imaginary * b.Imaginary;
            double real = (a.Real * b.Real + a.Imaginary * b.Imaginary) / conjugate;
            double imaginary = (a.Imaginary * b.Real - a.Real * b.Imaginary) / conjugate;
            return new Complex(real, imaginary);
        }
        // Проверка на равенство
        public static bool operator ==(Complex a, Complex b)
        {
            return a.Real == b.Real && a.Imaginary == b.Imaginary;
        }
        // Проверка на неравенство
        public static bool operator !=(Complex a, Complex b)
        {
            return !(a == b);
        }
    }
}
