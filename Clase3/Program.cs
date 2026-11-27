using System;
using Clase3.Controllers;

LibroControlador controlador = new LibroControlador();

controlador.AgregarLibro("Cien Años de Soledad", "Gabriel García Márquez");
controlador.AgregarLibro("1984", "George Orwell");
controlador.AgregarLibro("El Principito", "Antoine de Saint-Exupéry");

bool salir = false;

while (!salir)
{
    controlador.mostrarMenu();
    string opcion = Console.ReadLine() ?? string.Empty;
    Console.WriteLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Ingrese el título del libro: ");
            string tituloAgregar = Console.ReadLine() ?? string.Empty;
            Console.Write("Ingrese el autor del libro: ");
            string autor = Console.ReadLine() ?? string.Empty;
            controlador.AgregarLibro(tituloAgregar, autor);
            break;

        case "2":
            Console.Write("Ingrese el título del libro que desea prestar: ");
            string tituloPrestar = Console.ReadLine() ?? string.Empty;
            controlador.PrestarLibro(tituloPrestar);
            break;

        case "3":
            Console.Write("Ingrese el título del libro que desea devolver: ");
            string tituloDevolver = Console.ReadLine() ?? string.Empty;
            controlador.DevolverLibro(tituloDevolver);
            break;

        case "4":
            controlador.mostrarLibrosDisponibles();
            break;

        case "5":
            salir = true;
            Console.WriteLine("Hasta pronto.");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

    Console.WriteLine();
}

