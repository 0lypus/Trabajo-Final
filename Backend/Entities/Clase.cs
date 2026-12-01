namespace Gimnasio.Entities
{
    public class Clase
    {
        private int id;
        private string nombre = string.Empty;
        private string descripcion = string.Empty;
        private DateTime fechaHora;
        private int duracionMinutos;
        private int cupoMaximo;
        private int profesorId;
        private Profesor profesor = null;
        private List<Inscripcion> inscripciones = new List<Inscripcion>();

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

        public string Descripcion
        {
            get { return descripcion; }
            private set { descripcion = value; }
        }

        public DateTime FechaHora
        {
            get { return fechaHora; }
            private set { fechaHora = value; }
        }

        public int DuracionMinutos
        {
            get { return duracionMinutos; }
            private set { duracionMinutos = value; }
        }

        public int CupoMaximo
        {
            get { return cupoMaximo; }
            private set { cupoMaximo = value; }
        }

        public int ProfesorId
        {
            get { return profesorId; }
            private set { profesorId = value; }
        }

        public Profesor Profesor
        {
            get { return profesor; }
            private set { profesor = value; }
        }

        public ICollection<Inscripcion> Inscripciones
        {
            get { return inscripciones; }
            private set { inscripciones = value.ToList(); }
        }

        private Clase()
        {
        }

        public Clase(
            string nombre,
            string descripcion,
            DateTime fechaHora,
            int duracionMinutos,
            int cupoMaximo,
            Profesor profesor)
        {
            AsignarDatos(nombre, descripcion, fechaHora, duracionMinutos, cupoMaximo, profesor);
        }

        public void Actualizar(
            string nombre,
            string descripcion,
            DateTime fechaHora,
            int duracionMinutos,
            int cupoMaximo,
            Profesor profesor)
        {
            AsignarDatos(nombre, descripcion, fechaHora, duracionMinutos, cupoMaximo, profesor);
        }

        public int CuposDisponibles(int inscritos)
        {
            var cupos = Math.Max(0, CupoMaximo - inscritos);
            return cupos;
        }

        private void AsignarDatos(
            string nombre,
            string descripcion,
            DateTime fechaHora,
            int duracionMinutos,
            int cupoMaximo,
            Profesor profesor)
        {
            Nombre = TextoRequerido(nombre, "Nombre", 100);
            if (descripcion == null)
            {
                Descripcion = string.Empty;
            }
            else
            {
                Descripcion = descripcion.Trim();
            }

            if (Descripcion.Length > 300)
            {
                throw new ValidacionException("La descripción no puede superar los 300 caracteres.");
            }

            if (fechaHora == default)
            {
                throw new ValidacionException("La fecha y hora son obligatorias.");
            }

            if (duracionMinutos <= 0)
            {
                throw new ValidacionException("La duración debe ser mayor a cero.");
            }

            if (cupoMaximo <= 0)
            {
                throw new ValidacionException("El cupo máximo debe ser mayor a cero.");
            }

            if (profesor == null)
            {
                throw new ValidacionException("La clase debe tener un profesor.");
            }

            Profesor = profesor;
            ProfesorId = profesor.Id;
            FechaHora = fechaHora;
            DuracionMinutos = duracionMinutos;
            CupoMaximo = cupoMaximo;
        }

        private static string TextoRequerido(string valor, string campo, int maximo)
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
