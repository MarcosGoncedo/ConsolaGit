using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsolaGit
{
    public class Operaciones()
    {
        public int Sumar(int num1, int num2)
        {
            var num3 = num1 + num2;

            return num3;
        }

        public int Restar(int num1, int num2)
        {
            var num3 = num1 - num2;

            return num3;
        }

        public int Multiplicar(int num1, int num2)
        {
            var num3 = num1 * num2;

            return num3;
        }
    }
}
