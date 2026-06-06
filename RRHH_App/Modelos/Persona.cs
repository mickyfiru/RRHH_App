using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RRHH_App.Modelos
{
    public class Persona
    {
        [Key]
        public string RUT { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Nacionalidad { get; set; }
        public decimal Sueldo { get; set; }
        public DateTime FechaNacimiento { get; set; }

    }
}
