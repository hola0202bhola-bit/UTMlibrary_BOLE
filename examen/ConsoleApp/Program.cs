using System;
using System.Collections.Generic;
using System.Linq;
using Application;
using Core;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Iniciando aplicación de biblioteca...");

            IConsultar consultarService = new ConsultarService();

            // 1. Obtener todos los libros y autores
            var (allLibros, allAutores) = consultarService.ObtenerTodos();
            Console.WriteLine("\n--- Todos los Libros ---");
            foreach (var libro in allLibros)
            {
                Console.WriteLine($"- {libro.Nombre} ({libro.AnioPublicacion}) por {string.Join(", ", libro.Autores.Select(a => a.Nombre))}");
            }
            Console.WriteLine("\n--- Todos los Autores ---");
            foreach (var autor in allAutores)
            {
                Console.WriteLine($"- {autor.Nombre} ({autor.PaisDeOrigen}, {autor.AnioNacimiento})");
            }

            // 2. Obtener los libros de Sci-Fi
            Console.WriteLine("\n--- Libros de Ciencia Ficción ---");
            var librosSciFi = consultarService.ObtenerLibrosSciFi();
            foreach (var libro in librosSciFi)
            {
                Console.WriteLine($"- {libro.Nombre} por {string.Join(", ", libro.Autores.Select(a => a.Nombre))}");
            }

            // 3. Obtener los libros de Octavio Paz
            Console.WriteLine("\n--- Libros de Octavio Paz ---");
            var librosOctavioPaz = consultarService.ObtenerLibrosDeOctavioPaz();
            foreach (var libro in librosOctavioPaz)
            {
                Console.WriteLine($"- {libro.Nombre}");
            }

            // 4. Obtener escritores colombianos
            Console.WriteLine("\n--- Escritores Colombianos ---");
            var escritoresColombianos = consultarService.ObtenerEscritoresColombianos();
            foreach (var autor in escritoresColombianos)
            {
                Console.WriteLine($"- {autor.Nombre}");
            }

            // 5. Obtener autores que escriben novelas románticas
            Console.WriteLine("\n--- Autores de Novelas Románticas ---");
            var autoresRomanticos = consultarService.ObtenerAutoresNovelasRomanticas();
            foreach (var autor in autoresRomanticos)
            {
                Console.WriteLine($"- {autor.Nombre}");
            }

            // 6. Agregar un nuevo libro
            Console.WriteLine("\n--- Agregando un nuevo libro ---");
            var nuevoAutor = new Autor { Nombre = "Haruki Murakami", PaisDeOrigen = "Japón", AnioNacimiento = 1949 };
            var nuevoLibro = new Libro
            {
                Nombre = "Kafka en la orilla",
                Isbn = "978-8483837943",
                Genero = "Realismo Mágico",
                AnioPublicacion = 2002,
                Editorial = "Tusquets Editores",
                Autores = new List<Autor> { nuevoAutor }
            };
            consultarService.AgregarNuevoLibro(nuevoLibro);
            Console.WriteLine($"- '{nuevoLibro.Nombre}' agregado.");

            // Verificar que el nuevo libro se haya agregado
            Console.WriteLine("\n--- Todos los Libros (después de agregar) ---");
            var (updatedLibros, _) = consultarService.ObtenerTodos();
            foreach (var libro in updatedLibros)
            {
                Console.WriteLine($"- {libro.Nombre} ({libro.AnioPublicacion}) por {string.Join(", ", libro.Autores.Select(a => a.Nombre))}");
            }
        }
    }
}