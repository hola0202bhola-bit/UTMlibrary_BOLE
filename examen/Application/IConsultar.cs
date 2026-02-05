using Core;
using System.Collections.Generic;

namespace Application
{
    public interface IConsultar
    {
        (List<Libro> Libros, List<Autor> Autores) ObtenerTodos();
        List<Libro> ObtenerLibrosSciFi();
        List<Libro> ObtenerLibrosDeOctavioPaz();
        List<Autor> ObtenerEscritoresColombianos();
        List<Autor> ObtenerAutoresNovelasRomanticas();
        void AgregarNuevoLibro(Libro nuevoLibro);
    }
}