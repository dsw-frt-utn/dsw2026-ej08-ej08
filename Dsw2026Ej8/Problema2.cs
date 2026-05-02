using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema2
    {
        public String CrearResumenVenta(long productCode, String productDescription, int quantity, decimal unitPrice)
        {
            var venta = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = (quantity < 0)? 0 : quantity * unitPrice
            };
            return $"[{venta.Code}] - {venta.Description} - ${venta.Total}";
        }
    }
}
