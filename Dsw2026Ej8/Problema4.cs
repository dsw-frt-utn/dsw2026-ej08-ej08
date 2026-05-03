using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public class Problema4
    {
        public double CalculaPromedio(int? nota1, int? nota2, int? nota3)
        {
            int suma = 0;
            int cantNotas = 0;

            if(nota1.HasValue && nota1.Value >= 0 && nota1.Value <= 10)
            {
                suma += nota1.Value;
                cantNotas++;
            }
            if (nota2.HasValue && nota2.Value >= 0 && nota2.Value <= 10)
            {
                suma += nota2.Value;
                cantNotas++;
            }
            if (nota2.HasValue && nota2.Value >= 0 && nota2.Value <= 10)
            {
                suma += nota2.Value;
                cantNotas++;
            }
            if (cantNotas == 0)
            {
                return 0;
            }
            return suma / cantNotas;
        }
    }
}
