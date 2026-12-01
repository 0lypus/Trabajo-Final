namespace Gimnasio.Entities
{
    public enum EstadoInscripcion
    {
        Confirmada = 0,
        Cancelada = 1
    }

    public class Inscripcion
    {
        private int id;
        private int socioId;
        private Socio socio = null;
        private int claseId;
        private Clase clase = null;
        private DateTime fechaInscripcion;
        private EstadoInscripcion estado;

        public int Id
        {
            get { return id; }
            private set { id = value; }
        }

        public int SocioId
        {
            get { return socioId; }
            private set { socioId = value; }
        }

        public Socio Socio
        {
            get { return socio; }
            private set { socio = value; }
        }

        public int ClaseId
        {
            get { return claseId; }
            private set { claseId = value; }
        }

        public Clase Clase
        {
            get { return clase; }
            private set { clase = value; }
        }

        public DateTime FechaInscripcion
        {
            get { return fechaInscripcion; }
            private set { fechaInscripcion = value; }
        }

        public EstadoInscripcion Estado
        {
            get { return estado; }
            private set { estado = value; }
        }

        private Inscripcion()
        {
        }

        public Inscripcion(Socio socio, Clase clase)
        {
            if (socio == null)
            {
                throw new ValidacionException("La inscripción debe tener un socio.");
            }

            if (clase == null)
            {
                throw new ValidacionException("La inscripción debe tener una clase.");
            }

            Socio = socio;
            Clase = clase;
            SocioId = socio.Id;
            ClaseId = clase.Id;
            FechaInscripcion = DateTime.Now;
            Estado = EstadoInscripcion.Confirmada;
        }

        public bool EstaConfirmada
        {
            get
            {
                var confirmada = Estado == EstadoInscripcion.Confirmada;
                return confirmada;
            }
        }

        public void Cancelar()
        {
            if (!EstaConfirmada)
            {
                throw new ReglaNegocioException("La inscripción ya está cancelada.");
            }

            Estado = EstadoInscripcion.Cancelada;
        }

        public void Confirmar()
        {
            if (EstaConfirmada)
            {
                throw new ReglaNegocioException("La inscripción ya está confirmada.");
            }

            Estado = EstadoInscripcion.Confirmada;
        }
    }
}
