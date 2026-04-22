namespace GrupoWeb.Models
{
    public class Integrante
    {
        private int DNI;
        private string Nombre;
        private DateTime FechaNacimiento;
        private string Foto;
        private List<string> Familiares;
        private List<string> Intereses;

        public Integrante(int dni, string nombre, DateTime fechaNacimiento, string foto,
                          List<string> familiares, List<string> intereses)
        {
            DNI = dni;
            Nombre = nombre;
            FechaNacimiento = fechaNacimiento;
            Foto = foto;
            Familiares = familiares;
            Intereses = intereses;
        }
        public int GetDNI()
        {
            return DNI;
        }
        public string GetNombre()
        {
            return Nombre;
        }
        public string GetFechaNacimiento()
        {
            return FechaNacimiento.ToShortDateString();
        }
        public string GetFoto()
        {
            return Foto;
        }
        public List<string> GetFamiliares()
        {
            return Familiares;
        }
        public List<string> GetIntereses()
        {
            return Intereses;
        }
        public int Edad()
        {
            return DateTime.Today.Year - FechaNacimiento.Year -
                   (DateTime.Today < FechaNacimiento.AddYears(DateTime.Today.Year - FechaNacimiento.Year) ? 1 : 0);
        }
    }
}
