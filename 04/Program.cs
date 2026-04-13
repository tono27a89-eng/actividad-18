//Crear una clase Empleado con salario privado y en el get permitir mostrarlo solo si es mayor al salario mínimo (puedes definir uno),
//si no, devolver “Salario inválido”.

Empleado empleado = new Empleado();
bool validaSalario = false;
do
{
    Console.WriteLine("ingrese salario: ");
    if (decimal.TryParse(Console.ReadLine(), out decimal salario) )
    {
        empleado.Salario = salario;
        Console.WriteLine(empleado.MostrarSalario()); validaSalario = true;
    }
    else
    {
        Console.WriteLine("valor invalido");   validaSalario = false;
    }
}
while (validaSalario!= true);
class Empleado
{
    private decimal salario;
    private const decimal SalarioMinimo = 3896.50m; // Puedes definir el salario mínimo que desees

    public decimal Salario
    {
        get { return (salario >= SalarioMinimo) ? salario : 0; }
        set { salario = value; }
    }
    public string MostrarSalario()
    {
        return (salario >= SalarioMinimo) ? $"El salario del empleado es: {salario:f2}" : "Salario inválido";
    }
}