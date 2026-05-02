using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Product
    {

        //campos para pruebas
        private long _code;
        private String _description;
        private decimal _price;
        private int _quantity;

        public Product(long code, String description, decimal price, int quantity) {
            _code = code;
            _description = description;
            _price = price;
            _quantity = quantity;
        }

        public long GetCode() => _code;
        public String GetDescription() => _description;
        public decimal GetPrice() => _price;

        public void setDescription() {
            Console.WriteLine("Introducza la nueva descripción del producto: ");
            _description = Console.ReadLine(); //error, el producto original se modifica junto la copia
        }

        public String getTotalDescription(){
            return $"Descripción del producto: {_code} - {_description} - {_price} - {_quantity}";
        }
        
    }
}
