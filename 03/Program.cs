//Crear una clase Producto con precio privado y en el get verificar que no sea negativo; si lo es, devolver 0.


class Producto
{
    private decimal precio;
    public decimal Precio
    {
        get { return (precio >= 0) ? precio : 0; }
        set { precio = value; }
    }
}