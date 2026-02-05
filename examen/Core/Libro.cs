namespace Core
{
    public class Libro
    {
        public string Nombre { get; set; }
        public string Isbn { get; set; }
        public string Genero { get; set; }
        public int AnioPublicacion { get; set; }
        public string Editorial { get; set; }
        public List<Autor> Autores { get; set; } = new List<Autor>();
    }
}