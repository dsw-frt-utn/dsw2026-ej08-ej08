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

        public void SetDescription(string desc) => _description = desc;

        public String getTotalDescription(){
            return $"Descripción del producto: \n\tCodigo: [{_code}]\n\tDescripcion: {_description}\n\tPrecio: ${_price}\n\tCantidad: {_quantity}";
        }
        
    }
}
