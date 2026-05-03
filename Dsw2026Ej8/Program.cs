namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //caso de prueba ej n1:
            Product p1 = new(1000, "producto numero 1", 40, 5);
            
            Console.WriteLine("========== CASO DE PRUEBA EJ N°1 ==========");
            Console.WriteLine(p1.getTotalDescription());
            Console.WriteLine();
            Console.WriteLine("obtener formato:");
            Console.WriteLine("Etiqueta, descripcion, precio (en moneda)");
            Console.WriteLine(new ProductHelper().ObtenerEtiquetaProducto(1000, "producto 1", 40));
            Console.WriteLine();

            Console.WriteLine("========== CASO DE PRUEBA EJ N°2 ==========");
            Console.WriteLine(p1.getTotalDescription());
            Console.WriteLine();
            Console.WriteLine("Precio total de venta:");
            Console.WriteLine("Etiqueta, descripcion, precio (cantidad * precio)");
            Console.WriteLine(new Problema2().CrearResumenVenta(1000, "producto 1", 5, 40));
            Console.WriteLine();

            Console.WriteLine("========== CASO DE PRUEBA EJ N°3 ==========");
            Console.WriteLine(p1.getTotalDescription());
            Console.WriteLine();
            Console.WriteLine("Valor Original, Valor de la copia, Descripcion");
            Console.WriteLine(new Problema3().CompararCopias(p1.GetPrice(), p1));
            Console.WriteLine();
            Console.WriteLine(p1.getTotalDescription());
            Console.WriteLine();

            Console.WriteLine("========== CASO DE PRUEBA EJ N°4 ==========");
            Console.WriteLine("Tres parámetros con numeros");
            Console.WriteLine(new Problema4().CalcularPromedio(10, 10, 10));
            Console.WriteLine();
            Console.WriteLine("Dos parámetros con numeros, uno null");
            Console.WriteLine(new Problema4().CalcularPromedio(null, 10, 10));
            Console.WriteLine();
            Console.WriteLine("Tres parámetros con null");
            Console.WriteLine(new Problema4().CalcularPromedio(null, null, null));
            Console.WriteLine();

            Console.WriteLine("========== CASO DE PRUEBA EJ N°5 ==========");
            Console.WriteLine("Importe: 1000");
            Console.WriteLine("Importe Retail: " + new Problema5().ObtenerImporteFinal(new RetailSale(1000)));
            Console.WriteLine("Importe Total: " + new Problema5().ObtenerImporteFinal(new WholeSale(1000)));
            Console.WriteLine();

            Console.WriteLine("========== CASO DE PRUEBA EJ N°6 ==========");
            Console.WriteLine("Cadena de texto vacia");
            Console.WriteLine(new Problema6().NormalizarCodigoProducto(null));
            Console.WriteLine();
            Console.WriteLine("Cadena de texto");
            Console.WriteLine(new Problema6().NormalizarCodigoProducto("ab 123 x"));
            Console.WriteLine();
        }
    }
}
