using System;
using System.Linq;
using DesafioFinal.Data;
using DesafioFinal.Models;

namespace DesafioFinal.Services
{
    public class EfCoreService
    {
        public void RegistrarLibro(string titulo, string isbn)
        {
            // 1. Inicia un using con BibliotecaContext.
            using (var context = new BibliotecaContext())
            {
                // 2. Agrega un nuevo Libro al DbSet de Libros (asegúrate de poner Disponible = true).
                var libro = new Libro
                {
                    Titulo = titulo,
                    ISBN = isbn,
                    Disponible = true
                };
                context.Libros.Add(libro);

                // 3. Llama a SaveChanges().
                context.SaveChanges();
                Console.WriteLine($"Libro '{titulo}' registrado correctamente con ID {libro.Id}.");
            }
        }

        public void ConsultarLibrosDisponibles()
        {
            // 1. Inicia el contexto.
            using (var context = new BibliotecaContext())
            {
                // 2. Usa LINQ para buscar solo los libros donde Disponible == true.
                var librosDisponibles = context.Libros
                    .Where(l => l.Disponible == true)
                    .ToList();

                // 3. Recorre e imprime los libros encontrados.
                if (librosDisponibles.Any())
                {
                    Console.WriteLine("Libros disponibles:");
                    foreach (var libro in librosDisponibles)
                    {
                        Console.WriteLine($"ID: {libro.Id}, Título: {libro.Titulo}, ISBN: {libro.ISBN}");
                    }
                }
                else
                {
                    Console.WriteLine("No hay libros disponibles.");
                }
            }
        }

        public void ActualizarTituloLibro(int id, string nuevoTitulo)
        {
            // 1. Inicia el contexto y busca el libro con Find(id).
            using (var context = new BibliotecaContext())
            {
                var libro = context.Libros.Find(id);

                // 2. Si no es nulo, cambia el título y llama a SaveChanges().
                if (libro != null)
                {
                    libro.Titulo = nuevoTitulo;
                    context.SaveChanges();
                    Console.WriteLine($"Título del libro con ID {id} actualizado a '{nuevoTitulo}'.");
                }
                else
                {
                    Console.WriteLine($"No se encontró un libro con ID {id}.");
                }
            }
        }

        public void EliminarLibro(int id)
        {
            // 1. Inicia el contexto y busca el libro.
            using (var context = new BibliotecaContext())
            {
                var libro = context.Libros.Find(id);

                // 2. Usa context.Libros.Remove() y guarda los cambios.
                if (libro != null)
                {
                    context.Libros.Remove(libro);
                    context.SaveChanges();
                    Console.WriteLine($"Libro con ID {id} eliminado correctamente.");
                }
                else
                {
                    Console.WriteLine($"No se encontró un libro con ID {id} para eliminar.");
                }
            }
        }

        public void RealizarPrestamo(int usuarioId, int libroId)
        {
            // 1. Inicia el contexto y luego inicia una transacción con context.Database.BeginTransaction().
            using (var context = new BibliotecaContext())
            {
                using (var transaccion = context.Database.BeginTransaction())
                {
                    try
                    {
                        // 2. Dentro de un bloque try, busca el libro.
                        var libro = context.Libros.Find(libroId);

                        // 3. Si el libro existe y está disponible, cambia su propiedad Disponible a false.
                        if (libro != null && libro.Disponible)
                        {
                            libro.Disponible = false;

                            // 4. Haz context.SaveChanges() y luego trans.Commit().
                            context.SaveChanges();
                            transaccion.Commit();
                            Console.WriteLine($"Préstamo realizado: Usuario {usuarioId} tomó el libro '{libro.Titulo}' (ID {libroId}).");
                        }
                        else
                        {
                            // Si no está disponible o no existe, hacemos rollback y avisamos.
                            transaccion.Rollback();
                            if (libro == null)
                                Console.WriteLine($"No se encontró el libro con ID {libroId}.");
                            else
                                Console.WriteLine($"El libro '{libro.Titulo}' no está disponible para préstamo.");
                        }
                    }
                    catch (Exception ex)
                    {
                        // 5. En el bloque catch, usa trans.Rollback() por si algo falla.
                        transaccion.Rollback();
                        Console.WriteLine($"Error al realizar el préstamo: {ex.Message}");
                    }
                }
            }
        }
    }
}