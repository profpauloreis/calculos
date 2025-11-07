using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Calculos.Aritmetica;

namespace Calculos
{
    /// <summary>
    /// Implementação de operações de conversões.
    internal static class Conversoes
    {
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
