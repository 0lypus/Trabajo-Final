namespace Gimnasio.Entities
{
    public class Profesor : Persona
    {
        private string especialidad = string.Empty;
        private List<Clase> clases = new List<Clase>();

        public string Especialidad
        {
            get { return especialidad; }
            private set { especialidad = value; }
        }

        public ICollection<Clase> Clases
        {
            get { return clases; }
            private set { clases = value.ToList(); }
        }

        private Profesor()
        {
        }

        public Profesor(
            string nombre,
            string apellido,
            string email,
            string telefono,
            string especialidad) : base(nombre, apellido, email, telefono)
        {
            Especialidad = TextoRequerido(especialidad, "Especialidad", 100);
        }

        public override string ObtenerIdentificacion()
        {
            var identificacion = $"Prof. {NombreCompleto} ({Especialidad})";
            return identificacion;
        }
    }
}
