using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp
{

    //interface does the calculatons
    
    internal interface ICalculator
    {
        int Add(int x, int y);

        int Sub(int x, int y);

        int Mul (int x, int y);

        int Div(int x, int y);

    }
    class Calculator : ICalculator
    {
        public int Add(int x, int y)
        {
            return x + y;
        }
        public int Sub(int x, int y)
        {
            return x - y;
        }
        public int Mul(int x, int y)
        {
            return x * y;

        }

        public int Div(int x, int y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return x / y;
        }
    }
}