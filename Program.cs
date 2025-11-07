using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    internal class Program
    {
        /// <summary>
        /// Tipo de conversão de temperatura a utilizar.
        /// </summary>
        /// <param name="conversao">A conversao a efetuar</param>
        /// <param name="temperatura">A temperatura a converter</param>
        /// <returns>Resultado da conversao</returns>
        static void Main(string[] args)
        {
            Console.WriteLine("Aplicação Cálculos");

            Console.WriteLine($"4 + 2 = {Aritmetica.Somar(4, 2)}");
            Console.WriteLine($"4 - 2 = {Aritmetica.Subtrair(4, 2)}");

            double t1 = Conversoes.ConverterTemperatura(36, Aritmetica.ConversaoTemperatura.CelsiusParaFahrenheit);
            Console.WriteLine($"36 °C = {t1} °F");
            double t2 = Conversoes.ConverterTemperatura(100, Aritmetica.ConversaoTemperatura.FahrenheitParaCelsius);
            Console.WriteLine($"100 °F = {t2} °C");



            Console.ReadKey();
        }
    }
}
