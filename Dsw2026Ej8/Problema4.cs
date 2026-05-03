using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3){
            int suma = 0;
            int cantidad = 0;
            int?[] notas = { nota1, nota2, nota3 };

            foreach (var n in notas)
            {
                if (n.HasValue && n.Value > 0 && n.Value <= 10)
                {
                    suma += n.Value;
                    cantidad++;
                }
            }

            return (cantidad > 0)? suma / cantidad : 0;
        }
    }
}
