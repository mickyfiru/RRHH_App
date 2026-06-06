using System;
using System.Collections.Generic;
using System.Text;

namespace RRHH_App.Servicios
{
    public class ServicioLiquidacion
    {

        public decimal CalcularAFP(decimal sueldo)
        {
            return sueldo * 0.10m;
        }

        public decimal CalcularSalud(decimal sueldo)
        {
            return sueldo * 0.07m;
        }

        public decimal CalcularSueldoLiquido(decimal sueldo)
        {
            return sueldo - CalcularAFP(sueldo) - CalcularSalud(sueldo);
        }

    }
}
