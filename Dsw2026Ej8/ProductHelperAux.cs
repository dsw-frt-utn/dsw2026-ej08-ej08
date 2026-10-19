using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public partial class ProductHelper
    {
        public string FormateoPrecio(decimal price)
        {
            return price.ToString("C");
        }
    }
}
