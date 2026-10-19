using Ejercicio8;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ejercicio8
{
    public class Sale
    {
        public decimal Monto { get; set; }
        public virtual  decimal CalculateTotal()
        {
            return Monto;
        }
    }
    public class RetailSale : Sale
    {
        public override decimal CalculateTotal()
        {
            return Monto;
        }
    }
    
    public class WholesaleSale : Sale
    {
        private const decimal Descuento = 0.10m;
        public override decimal CalculateTotal()
        {
            return Monto - (Monto * Descuento);
        }

    }    

}
