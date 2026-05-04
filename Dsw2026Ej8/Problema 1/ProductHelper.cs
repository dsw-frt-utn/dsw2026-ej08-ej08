using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_1
{
    public partial class ProductHelper
    {
        public string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            string result = $"[{code}] {description} - {price:C2}";
            return result;

        }

    }
}
