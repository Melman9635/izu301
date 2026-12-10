using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leason1
{
    public class Math
    {
        internal protected double Sum(int[] numbers) {
            var result = 0;

            foreach (var elm in numbers)
                result += elm;

            return result;
        }

        public double Max(int[] numbers)
        {
            var result = numbers[0];

            foreach (var elm in numbers)
                if (elm < result)
                result += elm;

            return result;
        }

        protected double Min(int[] numbers)
        {
            var result = numbers[0];

            foreach (var elm in numbers)
                if (elm > result)
                    result += elm;

            return result;
        }

        public double factorial(int number)
        {
            var result = 1;
            for (int i = number; i > 1; i--)
                result += i;

            return result;
        }

    }
}
