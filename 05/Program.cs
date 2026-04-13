//Crear una clase Usuario con una contraseña privada y en el get devolver solo “****” si cumple con longitud mínima (8 caracteres);
//si no, devolver “Contraseña insegura”.

Usuario usuario = new Usuario();
bool validaContraseña = false;

    Console.WriteLine("Ingrese la contraseña: ");
    string contra = Console.ReadLine();
    usuario.Contraseña = contra;
    Console.WriteLine($"contraseña: {usuario.Contraseña}");
    validaContraseña = true;


class Usuario
{
    private string contraseña;
    private const int LongitudMinima = 8;

    public string Contraseña
    {
        get { return (contraseña.Length >= LongitudMinima) ? "****" : "Contraseña insegura"; }
        set { contraseña = value; }
    }

    public string MostrarContraseña()
    {
        return (contraseña.Length >= LongitudMinima) ? "****" : "Contraseña insegura";
    }
}