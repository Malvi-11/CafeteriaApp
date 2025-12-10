using System;

namespace CafeteriaApp
{
    // Clase base: todos los productos comparten estas propiedades
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        // Método virtual: se puede sobrescribir en las clases hijas
        public virtual decimal CalcularSubtotal(int cantidad)
        {
            return Precio * cantidad;
        }
    }

    // Clase hija Bebida
    public class Bebida : Producto
    {
        // Ejemplo: descuento del 10% en bebidas
        public override decimal CalcularSubtotal(int cantidad)
        {
            return (Precio * cantidad) * 0.9m;
        }
    }

    // Clase hija Comida
    public class Comida : Producto
    {
        // Ejemplo: aplicar IVA del 21% en comidas
        public override decimal CalcularSubtotal(int cantidad)
        {
            return (Precio * cantidad) * 1.21m;
        }
    }
}
