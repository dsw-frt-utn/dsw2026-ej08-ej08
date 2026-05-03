using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema6
    {
        public String NormalizarCodigoProducto(String? code){
            if (code == null){
                return "SIN_CODIGO";
            }

            return code.ToProductCode();
        }

    }
}
