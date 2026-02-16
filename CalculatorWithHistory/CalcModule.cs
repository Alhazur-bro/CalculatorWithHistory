using System;

namespace CalculatorWithHistory
{
    public static class CalcModule
    {
        public static double Calculate(double first, double second, string operation)
        {
            switch (operation)
            {
                case "+":
                    return first + second;

                case "-":
                    return first - second;

                case "*":
                    return first * second;

                case "/":
                    if (second == 0)
                        throw new DivideByZeroException("Деление на ноль невозможно.");

                    return first / second;

                default:
                    return 0;
            }
        }
    }
}
