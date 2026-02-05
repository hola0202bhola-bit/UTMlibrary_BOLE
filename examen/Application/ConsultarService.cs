using Core;
using System.Collections.Generic;
using System.Linq;

namespace Application
{
    public class ConsultarService : IConsultar
    {
        private List<Libro> _libros;
        private List<Autor> _autores;

        public ConsultarService()
        {
            // Initialize with dummy data
            _autores = new List<Autor>
            {
                new Autor { Nombre = "Isaac Asimov", PaisDeOrigen = "Rusia", AnioNacimiento = 1920 },
                new Autor { Nombre = "Octavio Paz", PaisDeOrigen = "México", AnioNacimiento = 1914 },
                new Autor { Nombre = "Gabriel García Márquez", PaisDeOrigen = "Colombia", AnioNacimiento = 1927 },
                new Autor { Nombre = "Laura Esquivel", PaisDeOrigen = "México", AnioNacimiento = 1950 },
                new Autor { Nombre = "J.K. Rowling", PaisDeOrigen = "Reino Unido", AnioNacimiento = 1965 },
                new Autor { Nombre = "Stephen King", PaisDeOrigen = "Estados Unidos", AnioNacimiento = 1947 },
                new Autor { Nombre = "Jane Austen", PaisDeOrigen = "Reino Unido", AnioNacimiento = 1775 }
            };

            _libros = new List<Libro>
            {
                new Libro
                {
                    Nombre = "Yo, Robot",
                    Isbn = "978-0553803700",
                    Genero = "Ciencia Ficción",
                    AnioPublicacion = 1950,
                    Editorial = "Doubleday",
                    Autores = new List<Autor> { _autores[0] }
                },
                new Libro
                {
                    Nombre = "Cien años de soledad",
                    Isbn = "978-0307474278",
                    Genero = "Realismo Mágico",
                    AnioPublicacion = 1967,
                    Editorial = "Sudamericana",
                    Autores = new List<Autor> { _autores[2] }
                },
                new Libro
                {
                    Nombre = "El Laberinto de la Soledad",
                    Isbn = "978-9681603517",
                    Genero = "Ensayo",
                    AnioPublicacion = 1950,
                    Editorial = "Fondo de Cultura Económica",
                    Autores = new List<Autor> { _autores[1] }
                },
                new Libro
                {
                    Nombre = "Poemas",
                    Isbn = "978-6071614744",
                    Genero = "Poesía",
                    AnioPublicacion = 1980,
                    Editorial = "Fondo de Cultura Económica",
                    Autores = new List<Autor> { _autores[1] }
                },
                new Libro
                {
                    Nombre = "Como agua para chocolate",
                    Isbn = "978-0385420177",
                    Genero = "Realismo Mágico",
                    AnioPublicacion = 1989,
                    Editorial = "Doubleday",
                    Autores = new List<Autor> { _autores[3] }
                },
                 new Libro
                {
                    Nombre = "It",
                    Isbn = "978-1501175464",
                    Genero = "Terror",
                    AnioPublicacion = 1986,
                    Editorial = "Viking Press",
                    Autores = new List<Autor> { _autores[5] }
                },
                 new Libro
                {
                    Nombre = "Fundación",
                    Isbn = "978-0553803717",
                    Genero = "Ciencia Ficción",
                    AnioPublicacion = 1951,
                    Editorial = "Gnome Press",
                    Autores = new List<Autor> { _autores[0] }
                },
                new Libro
                {
                    Nombre = "Orgullo y Prejuicio",
                    Isbn = "978-0141439518",
                    Genero = "Novela Romántica",
                    AnioPublicacion = 1813,
                    Editorial = "T. Egerton, Whitehall",
                    Autores = new List<Autor> { _autores[6] } // New author
                }
            };
        }

        public (List<Libro> Libros, List<Autor> Autores) ObtenerTodos()
        {
            return (_libros, _autores);
        }

        public List<Libro> ObtenerLibrosSciFi()
        {
            return _libros.Where(l => l.Genero == "Ciencia Ficción").ToList();
        }

        public List<Libro> ObtenerLibrosDeOctavioPaz()
        {
            return _libros.Where(l => l.Autores.Any(a => a.Nombre == "Octavio Paz")).ToList();
        }

        public List<Autor> ObtenerEscritoresColombianos()
        {
            return _autores.Where(a => a.PaisDeOrigen == "Colombia").ToList();
        }

        public List<Autor> ObtenerAutoresNovelasRomanticas()
        {
            return _autores.Where(a => _libros.Any(l => l.Autores.Contains(a) && l.Genero == "Novela Romántica")).ToList();
        }
         public void AgregarNuevoLibro(Libro nuevoLibro)
        {
            _libros.Add(nuevoLibro);
        }
    }
}