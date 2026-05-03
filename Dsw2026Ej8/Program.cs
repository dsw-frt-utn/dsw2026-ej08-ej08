namespace Ejercicio8;

class Program
{
    static void Main(string[] args)
    {
        
    }
    
}
public partial class ProductHelper
{
    public string ObtenerEtiquetaProducto(long code, string description, decimal price)
    {
        string formateoPrecio = FormateoPrecio(price);
        return $"[{code}], {description}, {formateoPrecio}";
    }
}

