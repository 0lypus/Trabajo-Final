namespace Gimnasio.Entities
{
    public class Socio : Persona
    {
        private string numeroSocio = string.Empty;
        private DateTime fechaVencimiento;
        private List<Inscripcion> inscripciones = new List<Inscripcion>();

        public string NumeroSocio
        {
            get { return numeroSocio; }
            private set { numeroSocio = value; }
        }

        public DateTime FechaVencimiento
        {
            get { return fechaVencimiento; }
            private set { fechaVencimiento = value; }
        }

        public ICollection<Inscripcion> Inscripciones
        {
            get { return inscripciones; }
            private set { inscripciones = value.ToList(); }
        }

        private Socio()
        {
        }

        public Socio(
            string nombre,
            string apellido,
            string email,
            string telefono,
            string numeroSocio,
            DateTime fechaVencimiento) : base(nombre, apellido, email, telefono)
        {
            NumeroSocio = TextoRequerido(numeroSocio, "NumeroSocio", 30);

            if (fechaVencimiento == default)
            {
                throw new ValidacionException("La fecha de vencimiento es obligatoria.");
            }

            FechaVencimiento = fechaVencimiento.Date;
        }

        public bool EstaAlDia(DateTime fecha)
        {
            var alDia = FechaVencimiento.Date >= fecha.Date;
            return alDia;
        }

        public void Renovar(DateTime nuevaFecha)
        {
            if (nuevaFecha == default)
            {
                throw new ValidacionException("La nueva fecha de vencimiento es obligatoria.");
            }

            if (nuevaFecha.Date <= FechaVencimiento.Date)
            {
                throw new ReglaNegocioException("La nueva fecha debe ser posterior al vencimiento actual.");
            }

            FechaVencimiento = nuevaFecha.Date;
        }

        public override string ObtenerIdentificacion()
        {
            var identificacion = $"{NumeroSocio} - {NombreCompleto}";
            return identificacion;
        }
    }
}
