//Crear una clase Estudiante con una edad privada y en el get validar que esté entre 0 y 100;
//si no cumple, devolver un valor por defecto como 0.
Estudiante estudiante = new Estudiante();
Console.WriteLine("Ingrese la edad del estudiante: ");
if (int.TryParse(Console.ReadLine(), out int edad))
{
    estudiante.Edad = edad;
    Console.WriteLine($"La edad del estudiante es: {estudiante.Edad}");
}
else
{
    Console.WriteLine("Entrada no válida. La edad se establecerá en 0.");
    estudiante.Edad = 0;
    Console.WriteLine($"La edad del estudiante es: {estudiante.Edad}");
}
class Estudiante
{
    private int edad;
    public int Edad
    {
        get { return (edad >= 0 && edad <= 100) ? edad : 0; }
        set { if (value >= 0 && value <= 100) { edad = value; } else { edad = 0; } }
    }
}