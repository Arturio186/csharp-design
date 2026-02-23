using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Incapsulation.RationalNumbers
{
    public class Rational
    {
        private readonly bool isNan = false;
        private readonly double numerator;
        private readonly double denominator;

        public Rational(double numerator, double denominator = 1, bool isNaN = false)
        {
            this.isNan = denominator == 0 || isNaN;

            this.numerator = numerator;
            this.denominator = denominator;

            int del = 1;

            if (numerator != 0 && denominator != 0)
                del = CalculateNOD((int)Math.Abs(numerator), (int)Math.Abs(denominator));

            if (this.numerator == 0)
                this.denominator = 1;

            if (this.denominator < 0) 
            {
                this.numerator *= -1;
                this.denominator *= -1;
            }

            this.numerator /= del;
            this.denominator /= del;
        }

        public bool IsNan { get { return isNan; } }

        public double Numerator { get { return numerator; } }

        public double Denominator { get { return denominator; } }

        public static Rational operator +(Rational left, Rational right)
        {
            return new Rational(
                left.Numerator * right.Denominator + right.Numerator * left.Denominator,
                right.Denominator * left.Denominator);
        }

        public static Rational operator *(Rational left, Rational right)
        {
            return new Rational(
                left.Numerator * right.Numerator,
                right.Denominator * left.Denominator);
        }
        public static Rational operator /(Rational left, Rational right)
        {
            //Rational reversedRight = new Rational(right.Denominator, right.Numerator);

            //return left * reversedRight;
            return new Rational(
                left.Numerator * right.Denominator,
                left.Denominator * right.Numerator, left.isNan || right.isNan);
        }

        public static Rational operator -(Rational left, Rational right)
        {
            return new Rational(
                left.Numerator * right.Denominator - right.Numerator * left.Denominator,
                right.Denominator * left.Denominator);
        }

        public static implicit operator double(Rational target)
        {
            if (target.isNan)
                return double.NaN;

            return target.Numerator / target.Denominator;
        }

        public static explicit operator int(Rational value)
        {
            if (value.Denominator == 1 || value.Denominator == value.Numerator)
                return (int)(value.Numerator / value.Denominator);

            throw new Exception();
        }

        public static implicit operator Rational(int i)
        {
            return new Rational(i);
        }

        static int CalculateNOD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }
}
