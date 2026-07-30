using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public class Problema4
    {
        public double CalculaPromedio(int? nota1, int? nota2, int? nota3)
        {
            int?[] notas = { nota1, nota2, nota3 };
            int suma = 0;
            int cantNotas = 0;

            foreach (var nota in notas)
            {
                if (nota.HasValue && nota.Value >= 0 && nota.Value <= 10)
                {
                    suma += nota.Value;
                    cantNotas++;
                }
            }
            if (cantNotas == 0)
            {
                return 0;
            }
            return (double)suma / cantNotas;
        }
    }
}
