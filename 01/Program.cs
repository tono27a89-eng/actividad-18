
decimal cantidad;
Cuentabancaria cuenta = new Cuentabancaria(100);
Console.WriteLine("Ingrese la cantidad a depositar:");  
if (decimal.TryParse(Console.ReadLine(), out cantidad))
{
    cuenta.Depositar(cantidad);
}
else
{
    Console.WriteLine("Entrada no válida. Por favor, ingrese un valor valido.");
}


class Cuentabancaria
{
    private decimal saldo;
    public Cuentabancaria(decimal cuentaincial )
    {
        saldo = cuentaincial    ;
    }
    public decimal Saldo 
    {  
        get{ if (saldo > 0) { return saldo; } else { return 0; } }
    }
    public void Depositar(decimal cantidad)
    {
        if (cantidad > 0)
        {
            saldo += cantidad;
            Console.WriteLine($"Depósito exitoso. Nuevo saldo: {saldo}");
        }
        else
        {
            Console.WriteLine("Cantidad de depósito no válida.");
        }
    }

}

    
