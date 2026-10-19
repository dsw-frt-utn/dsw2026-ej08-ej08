using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio8
{
    public class Product
    {
        public string Description { get; set; }

        public Product (string description)
        {
            Description = description;
        }

        public void ModificarDescription(string nuevaDescription)
        {
            Description = nuevaDescription;
        }
    }
}
