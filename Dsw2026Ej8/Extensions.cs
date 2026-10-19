using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public static class Extensions
    {
        public static string ToProductCode(this string? code)
        {
            if(code == null)
                return "SIN-CODIGO";
            
            return code.Trim()
                           .ToUpper()
                           .Replace(" ", "-");
            
        }
    }
}
