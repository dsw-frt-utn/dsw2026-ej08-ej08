namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //caso de prueba ej n1:
            Product p1 = new(1000, "producto numero 1", 40, 5);
            
            Console.WriteLine("=== CASO DE PRUEBA EJ N°1 ===");
            Console.WriteLine(new ProductHelper().ObtenerEtiquetaProducto(1000, "producto 1", 40));
            Console.WriteLine();
            Console.WriteLine("=== CASO DE PRUEBA EJ N°2 ===");
            Console.WriteLine(new Problema2().CrearResumenVenta(1000, "producto 1", 5, 40));
            Console.WriteLine();
            Console.WriteLine(new Problema3().CompararCopias(p1.GetPrice(), p1));
            Console.WriteLine(p1.getTotalDescription());
            //Console.WriteLine


        }
    }
}
