//Crear una clase Producto con precio privado y en el get verificar que no sea negativo; si lo es, devolver 0.
Producto producto = new Producto();
Console.WriteLine("Ingrese el precio del producto: ");
if (decimal.TryParse(Console.ReadLine(), out decimal precio) && precio >= 0)
{
    producto.Precio = precio;
    Console.WriteLine($"El precio del producto es: {producto.Precio}");
}
else
{
    Console.WriteLine($"Entrada no válida. El precio del producto es: {producto.Precio}");
} 

class Producto
{
    private decimal precio;
    public decimal Precio
    {
        get { return (precio >= 0) ? precio : 0; }
        set { precio = value; }
    }
}