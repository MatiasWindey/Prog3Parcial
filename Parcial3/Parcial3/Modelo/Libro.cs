namespace Parcial3.Metodos
{
    public class Libro
    {
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Autor {  get; set; }

        public int Stock { get; set; }



        public Libro(string titulo, string autor, int stock)
        {
            this.Titulo = titulo;
            this.Autor = autor;
            this.Stock = stock;


        }

        public Libro() { }
    }
}
