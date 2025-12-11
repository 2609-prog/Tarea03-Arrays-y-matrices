using System;

// Clase Estudiante: almacena los datos requeridos por el enunciado
// ------------------------------------------------------------
class Estudiante
{
    public int ID { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string[] Telefonos { get; set; } = new string[3];
}

// Programa principal
class Program
{
    static void Main()
    {
        Estudiante est = new Estudiante();

        Console.WriteLine("===== REGISTRO DE ESTUDIANTE =====\n");

        Console.Write("Ingrese ID del estudiante: ");
        est.ID = int.Parse(Console.ReadLine()!);

        Console.Write("Ingrese nombres: ");
        est.Nombres = Console.ReadLine()!;

        Console.Write("Ingrese apellidos: ");
        est.Apellidos = Console.ReadLine()!;

        Console.Write("Ingrese dirección: ");
        est.Direccion = Console.ReadLine()!;

        Console.WriteLine("\n--- INGRESO DE TELÉFONOS ---");
        for (int i = 0; i < est.Telefonos.Length; i++)
        {
            Console.Write($"Ingrese teléfono {i + 1}: ");
            est.Telefonos[i] = Console.ReadLine()!;
        }

        Console.WriteLine("\n===== DATOS REGISTRADOS =====");
        Console.WriteLine($"ID: {est.ID}");
        Console.WriteLine($"Nombres: {est.Nombres}");
        Console.WriteLine($"Apellidos: {est.Apellidos}");
        Console.WriteLine($"Dirección: {est.Direccion}");
        Console.WriteLine("Teléfonos registrados:");
        foreach (var tel in est.Telefonos)
        {
            Console.WriteLine("- " + tel);
        }

        Console.WriteLine("\nRegistro completado correctamente.");
    }
}


