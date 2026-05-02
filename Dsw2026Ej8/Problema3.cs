using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema3
    {
        public String CompararCopias(decimal originalValue, Product product){
            decimal copyValue = originalValue;
            copyValue++;

            Product copyProduct = product;
            copyProduct.setDescription();

            return $"{originalValue} - {copyValue} - {product.GetDescription()}";
        }
    }
}
