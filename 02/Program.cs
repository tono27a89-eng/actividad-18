//Crear una clase Estudiante con una edad privada y en el get validar que esté entre 0 y 100;
//si no cumple, devolver un valor por defecto como 0.
Estudiante estudiante = new Estudiante();
bool validaredad = false;
do
{  
Console.WriteLine("Ingrese la edad del estudiante: ");
if (int.TryParse(Console.ReadLine(), out int eda)&& eda >= 0 && eda <= 100)
{
    estudiante.Edad = eda;
    Console.WriteLine($"La edad del estudiante es: {estudiante.Edad}");validaredad = true;
}
else
{
    Console.WriteLine($"Entrada no válida La edad del estudiante es: {estudiante.Edad}");  validaredad = false;
    }
}
while (validaredad != true);
class Estudiante
{
    private int edad;
    public int Edad
    {
        get { return (edad >= 0 && edad <= 100) ? edad : 0; }
        set { edad = value;}
    }
}