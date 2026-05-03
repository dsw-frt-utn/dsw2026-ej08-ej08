using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema3
    {
        public string CompararCopias(decimal originalValue, Product product)
        {
            decimal copiaValor = originalValue;
            copiaValor++;

            Product copiaProducto = product;
            copiaProducto.SetDescription("Modificado");

            return $"${originalValue} - ${copiaValor} - {product.GetDescription()}";
        }
    }
}
