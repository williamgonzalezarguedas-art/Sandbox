using System;
using System.Collections.Generic;
using System.Text;
using Clase3.Models;
using Clase3.Views;

namespace Clase3.Controllers
{
    /// <summary>
    /// Controlador para gestionar las operaciones relacionadas con los libros.
    /// </summary>
    public class LibroControlador
    {   
        private LibroVista  vista = new LibroVista();
        private List<Libro> libros = new List<Libro>();

        /// <summary>
        /// Muestra el menu principal en pantalla. 
        /// </summary>
        public void mostrarMenu()
        {
            vista.MostrarMenu();
        }

        /// <summary>
        /// Agrega un nuevo libro a la lista de libros.
        /// </summary>
        /// <param name="titulo"></param>
        /// El titulo del libro a agregar.
        /// <param name="autor"></param>
        /// autor del libro a agregar.
        public void AgregarLibro(string titulo, string autor)
        {
            Libro libro = new Libro(titulo, autor);
            libros.Add(libro);
            vista.MostrarMensaje($"El libro '{titulo}' ha sido agregado.");
        }

        /// <summary>
        /// Muestra la lista de libros disponibles en la biblioteca.
        /// </summary>
        public void mostrarLibrosDisponibles()
        {
            vista.MostrarLibrosDisponibles(libros);
        }

        /// <summary>
        /// Presta un libro buscando por su título.
        /// </summary>
        /// <param name="titulo">Título del libro que se desea prestar.</param>
        public void PrestarLibro(string titulo)
        {
            Libro? libro = BuscarLibro(titulo);

            if (libro is null)
            {
                vista.MostrarMensaje($"No se encontró el libro '{titulo}'.");
                return;
            }

            libro.Prestar();
        }

        /// <summary>
        /// Devuelve un libro buscando por su título.
        /// </summary>
        /// <param name="titulo">Título del libro que se desea devolver.</param>
        public void DevolverLibro(string titulo)
        {
            Libro? libro = BuscarLibro(titulo);

            if (libro is null)
            {
                vista.MostrarMensaje($"No se encontró el libro '{titulo}'.");
                return;
            }

            libro.Devolver();
        }

        private Libro? BuscarLibro(string titulo)
        {
            foreach (Libro libro in libros)
            {
                if (string.Equals(libro.Titulo, titulo, StringComparison.OrdinalIgnoreCase))
                {
                    return libro;
                }
            }

            return null;
        }

    }
}
