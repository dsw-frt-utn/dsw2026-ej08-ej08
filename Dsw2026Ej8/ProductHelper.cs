using System;
using System.Collections.Generic;
using System.Text;

//Problema N°1

namespace Dsw2026Ej8
{
    public partial class ProductHelper
    {
        public string ObtenerEtiquetaProducto(long code, string descripcion, decimal price)
        {
            return $"[{code}]: {descripcion} - {FormatearPrecio(price)}";
        }
    }
}
