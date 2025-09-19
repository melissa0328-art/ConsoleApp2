namespace ConsoleApp2
{
    internal class ropa : Ropa
    {
        private Ropa.Nombre nombre;
        private Ropa.Talla talla;
        private Ropa.Color color;
        private Ropa.Marca marca;
        private Ropa.Precio precio;

        public ropa(Ropa.Nombre nombre, Ropa.Talla talla, Ropa.Color color, Ropa.Marca marca, Ropa.Precio precio)
        {
            this.nombre = nombre;
            this.talla = talla;
            this.color = color;
            this.marca = marca;
            this.precio = precio;
        }
    }
}