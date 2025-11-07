using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    /// <summary>
    /// Classe para operações aritméticas.
    /// </summary>
    internal class Aritmetica
    {
        /// <summary>
        /// Soma dois números inteiros.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>Retorna a soma de dois numeros</returns>
        public int Somar(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Sutrair dois números inteiros.
        /// </summary>
        /// <param name="a">a</param>
        /// <param name="b">b</param>
        /// <returns>Retorna a subtração de dois numeros</returns>
        public int Subtrair(int a, int b)
        {
            return a - b;
        }

    }
}
