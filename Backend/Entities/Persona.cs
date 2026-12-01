namespace Gimnasio.Entities
{
    public abstract class Persona
    {
        private int id;
        private string nombre = string.Empty;
        private string apellido = string.Empty;
        private string email = string.Empty;
        private string telefono = string.Empty;

        public int Id
        {
            get { return id; }
            private set { id = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            private set { nombre = value; }
        }

        public string Apellido
        {
            get { return apellido; }
            private set { apellido = value; }
        }

        public string Email
        {
            get { return email; }
            private set { email = value; }
        }

        public string Telefono
        {
            get { return telefono; }
            private set { telefono = value; }
        }

        protected Persona()
        {
        }

        protected Persona(string nombre, string apellido, string email, string telefono)
        {
            AsignarDatos(nombre, apellido, email, telefono);
        }

        public string NombreCompleto
        {
            get
            {
                var nombreCompleto = $"{Nombre} {Apellido}";
                return nombreCompleto;
            }
        }

        public abstract string ObtenerIdentificacion();

        public void ActualizarDatos(string nombre, string apellido, string email, string telefono)
        {
            AsignarDatos(nombre, apellido, email, telefono);
        }

        private void AsignarDatos(string nombre, string apellido, string email, string telefono)
        {
            Nombre = TextoRequerido(nombre, "Nombre", 80);
            Apellido = TextoRequerido(apellido, "Apellido", 80);
            Email = TextoRequerido(email, "Email", 120);
            Telefono = TextoRequerido(telefono, "Telefono", 30);

            if (!Email.Contains('@'))
            {
                throw new ValidacionException("El email debe tener un formato válido.");
            }
        }

        protected static string TextoRequerido(string valor, string campo, int maximo)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ValidacionException($"El campo {campo} es obligatorio.");
            }

            var texto = valor.Trim();
            if (texto.Length > maximo)
            {
                throw new ValidacionException($"El campo {campo} no puede superar los {maximo} caracteres.");
            }

            return texto;
        }
    }
}
