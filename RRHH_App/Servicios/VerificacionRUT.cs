using System;
using System.Collections.Generic;
using System.Text;

namespace RRHH_App.Servicios
{
    public class VerificacionRUT
    {
        public static bool ValidarRut(string rut)
        {
            if (string.IsNullOrEmpty(rut)) return false;

            rut = rut.Replace(".", "").Replace("-", "").ToUpper().Trim();

            if (rut.Length < 2) return false;

            string cuerpo = rut[..^1];
            char dv = rut[^1];

            if (!cuerpo.All(char.IsDigit)) return false;

            int suma = 0;
            int multiplicador = 2;

            for (int i = cuerpo.Length - 1; i >= 0; i--)
            {
                suma += int.Parse(cuerpo[i].ToString()) * multiplicador;
                multiplicador = multiplicador == 7 ? 2 : multiplicador + 1;
            }

            int resto = suma % 11;
            char dvEsperado = resto switch
            {
                0 => '0',
                1 => 'K',
                _ => (char)('0' + (11 - resto))
            };

            return dv == dvEsperado;
        }
    }
}
