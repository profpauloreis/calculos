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
    internal static class Aritmetica
    {
        /// <summary>
        /// Tipo de conversão de temperatura.
        /// </summary>
        
        public enum ConversaoTemperatura
        {
            Nulo = 0,
            CelsiusParaFahrenheit,
            FahrenheitParaCelsius
        }

        /// <summary>
        /// Soma dois números inteiros.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>Retorna a soma de dois numeros</returns>
        public static int Somar(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Sutrair dois números inteiros.
        /// </summary>
        /// <param name="a">a</param>
        /// <param name="b">b</param>
        /// <returns>Retorna a subtração de dois numeros</returns>
        public static int Subtrair(int a, int b)
        {
            return a - b;
        }

        public static double ConverterTemperatura(double valor, ConversaoTemperatura tipoConversao)
        {
            switch (tipoConversao)
            {
                case ConversaoTemperatura.CelsiusParaFahrenheit:
                    return (valor * 9 / 5) + 32;
                case ConversaoTemperatura.FahrenheitParaCelsius:
                    return (valor - 32) * 5 / 9;
                default:
                    throw new ArgumentException("Tipo de conversão inválido.");
            }
        }

    }
}
