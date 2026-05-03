using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class WholeSale : Sale
    {
        public WholeSale(decimal amount) : base(amount) { }
        public override decimal CalculateTotal()
        {
            return Amount * 0.9m;
        }
    }
}
