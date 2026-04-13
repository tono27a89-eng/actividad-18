//Crear una clase CuentaBancaria donde el saldo sea privado y en el get solo se pueda mostrar si es mayor a 0; si no,
//devolver “Saldo no disponible”.
using System.Threading.Channels;

decimal cantidad;
Console.WriteLine("ingrese la cantidad del saldo inicial: ");if (decimal.TryParse(Console.ReadLine(), out cantidad))
{
    Console.WriteLine("saldo inicial guardado");
}
Cuentabancaria cuenta = new Cuentabancaria(cantidad);
Console.WriteLine(cuenta.Saldo);



class Cuentabancaria
{
    private decimal saldo;
    public Cuentabancaria(decimal cuentaincial )
    {
        saldo = cuentaincial    ;
    }
    public decimal Saldo 
    {
        get { if (saldo > 0) { return saldo;  } else { Console.WriteLine("no existe saldo"); return 0; } } 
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

    
