

class Cuentabancaria
{
    private decimal saldo;
    public decimal Saldo 
    {  
        get{ if (saldo > 0) { return saldo; Console.WriteLine($"Saldo positivo: {saldo}"); } else { return 0; Console.WriteLine("saldo no disponible"); } }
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

    
