using System;

// Clase que representa a un estudiante
// Aquí definimos todos los datos que almacenará el objeto Estudiante.
class Estudiante
{
    // ID numérico del estudiante
    public int ID;

    // Nombres del estudiante
    public string Nombres;

    // Apellidos del estudiante
    public string Apellidos;

    // Dirección del estudiante
    public string Direccion;

    // Arreglo que almacenará 3 números de teléfono
    // El tamaño del array se fija en 3 porque el enunciado lo requiere.
    public string[] Telefonos = new string[3];
}

class Program
{
    static void Main()
    {
        // Se crea una instancia (objeto) de la clase Estudiante
        // En esta variable se guardará toda la información ingresada.
        Estudiante est = new Estudiante();

        // Ingreso de datos básicos
        // Cada Console.Write pide información y Console.ReadLine la recibe del usuario.
        Console.Write("Ingrese ID del estudiante: ");
        est.ID = int.Parse(Console.ReadLine()); // Convertimos el texto a número entero

        Console.Write("Ingrese nombres: ");
        est.Nombres = Console.ReadLine();

        Console.Write("Ingrese apellidos: ");
        est.Apellidos = Console.ReadLine();

        Console.Write("Ingrese dirección: ");
        est.Direccion = Console.ReadLine();

        // Ingreso de teléfonos dentro de un ciclo for
        // El ciclo se repite 3 veces porque el array tiene 3 posiciones.
        Console.WriteLine("\n--- INGRESO DE TELÉFONOS ---");
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"Ingrese teléfono {i + 1}: ");
            // Cada número de teléfono se almacena en la posición correspondiente del array
            est.Telefonos[i] = Console.ReadLine();
        }

        // Impresión de todos los datos ingresados
        // Aquí mostramos la información almacenada en el objeto.
        Console.WriteLine("\n--- DATOS REGISTRADOS ---");
        Console.WriteLine($"ID: {est.ID}");
        Console.WriteLine($"Nombres: {est.Nombres}");
        Console.WriteLine($"Apellidos: {est.Apellidos}");
        Console.WriteLine($"Dirección: {est.Direccion}");

        Console.WriteLine("Teléfonos registrados:");
        // Recorremos el array con foreach para imprimir cada teléfono
        foreach (var tel in est.Telefonos)
        {
            Console.WriteLine("- " + tel);
        }
    }
}



