using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copia = originalValue;
            copia++;
            Product productoCopia = product;
            productoCopia.ModificarDescription("Descripcion del producto modificada");

            return $"{originalValue} - {copia} - {product.Description}";
        }
    }
}
