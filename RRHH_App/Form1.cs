using System.Windows.Forms.Design;
using RRHH_App.Modelos;
using RRHH_App.Servicios;

namespace RRHH_App
{
    public partial class Form1 : Form
    {
        private ServicioLiquidacion _liquidacion = new ServicioLiquidacion();

        public Form1()
        {
            InitializeComponent();
            CargarDatos();
            txtSueldoLiquido.ReadOnly = true;
        }

        private void CargarDatos()
        {
            using (var context = new RRHHContext())
            {
                dataGridView1.DataSource = context.Personas.ToList();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!VerificacionRUT.ValidarRut(txtRut.Text))
            {
                MessageBox.Show("RUT inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtSueldo.Text, out decimal sueldo) || sueldo <= 0)
            {
                MessageBox.Show("Sueldo inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var persona = new Persona
            {
                RUT = txtRut.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Nacionalidad = txtNacionalidad.Text.Trim(),
                Sueldo = sueldo,
                FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text)
            };

            using (var context = new RRHHContext())
            {
                context.Personas.Add(persona);
                context.SaveChanges();
            }
            MessageBox.Show("Persona guardada correctamente.");
            LimpiarCampos();
            CargarDatos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            using (var context = new RRHHContext())
            {
                var persona = context.Personas.Find(txtRut.Text.Trim());
                if (persona == null)
                {
                    MessageBox.Show("RUT no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                persona.Nombre = txtNombre.Text.Trim();
                persona.Apellido = txtApellido.Text.Trim();
                persona.Nacionalidad = txtNacionalidad.Text.Trim();
                persona.Sueldo = decimal.Parse(txtSueldo.Text);
                persona.FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text);

                context.SaveChanges();
            }
            MessageBox.Show("Persona modificada correctamente.");
            LimpiarCampos();
            CargarDatos();
        }



        private void btnBuscar_Click(object sender, EventArgs e)
        {
            using (var context = new RRHHContext())
            {
                string nacionalidad = txtBuscarNacionalidad.Text.Trim();
                dataGridView1.DataSource = context.Personas
                    .Where(p => p.Nacionalidad.Contains(nacionalidad))
                    .ToList();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void txtSueldo_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtSueldo.Text, out decimal sueldo))
            {
                txtSueldoLiquido.Text = _liquidacion.CalcularSueldoLiquido(sueldo).ToString("N2");
            }
            else
            {
                txtSueldoLiquido.Text = "";
            }
        }

        private void LimpiarCampos()
        {
            txtRut.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtNacionalidad.Text = "";
            txtSueldo.Text = "";
            txtFechaNacimiento.Text = "";
            txtSueldoLiquido.Text = "";
        }

        private void txtSueldo_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtSueldoLiquido_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private bool Formateandorut { get; set; } = false;
        private void txtRut_TextChanged(object sender, EventArgs e)
        {
            if (Formateandorut) return;

            int posicionCursor = txtRut.SelectionStart;
            string rut = txtRut.Text.Replace(".", "").Replace("-", "").ToUpper();

            if (string.IsNullOrWhiteSpace(rut))
            {
                txtRut.Text = "";
                return;
            }
            //permitir solo números y K
            rut = new string(rut.Where(c => char.IsDigit(c) || c == 'K').ToArray());

            if (rut.Length > 9)
            {
                rut = rut.Substring(0, 9);
            }

            
            txtRut.Text = FormatearRut(rut);
            //dejar elcursor al final
            txtRut.SelectionStart = txtRut.Text.Length;
            Formateandorut = false;

        }
        private string FormatearRut(string rut)
        {
            if (rut.Length <= 1)
                return rut;
            string cuerpo = rut.Substring(0, rut.Length - 1);
            string dv = rut.Substring(rut.Length - 1, 1);
            // Formatear el cuerpo con puntos cada tres dígitos
                string cuerpoFormateado = "";
                for (int i = cuerpo.Length - 1, j = 0; i >= 0; i--, j++)
                {
                    cuerpoFormateado = cuerpo[i] + cuerpoFormateado;
                    if (j % 3 == 2 && i != 0)
                    {
                        cuerpoFormateado = "." + cuerpoFormateado;
                    }
                }
                return $"{cuerpoFormateado}-{dv}";
        }
    }
}