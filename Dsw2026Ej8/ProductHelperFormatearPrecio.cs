using System;
using System.Collections.Generic;
using System.Text;

//Extensión del producto N°1

namespace Dsw2026Ej8
{
    public partial class ProductHelper
    {
        public string FormatearPrecio(decimal price) => price.ToString("C");
    }
}
