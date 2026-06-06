namespace RRHH_App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtRut = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtNacionalidad = new TextBox();
            txtSueldo = new TextBox();
            txtFechaNacimiento = new TextBox();
            txtSueldoLiquido = new TextBox();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnLimpiar = new Button();
            txtBuscarNacionalidad = new TextBox();
            btnBuscar = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtRut
            // 
            txtRut.Location = new Point(157, 58);
            txtRut.Margin = new Padding(4, 5, 4, 5);
            txtRut.Name = "txtRut";
            txtRut.Size = new Size(141, 31);
            txtRut.TabIndex = 0;
            txtRut.TextChanged += txtRut_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(157, 103);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(141, 31);
            txtNombre.TabIndex = 1;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(157, 155);
            txtApellido.Margin = new Padding(4, 5, 4, 5);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(141, 31);
            txtApellido.TabIndex = 2;
            // 
            // txtNacionalidad
            // 
            txtNacionalidad.Location = new Point(157, 203);
            txtNacionalidad.Margin = new Padding(4, 5, 4, 5);
            txtNacionalidad.Name = "txtNacionalidad";
            txtNacionalidad.Size = new Size(141, 31);
            txtNacionalidad.TabIndex = 3;
            // 
            // txtSueldo
            // 
            txtSueldo.Location = new Point(157, 252);
            txtSueldo.Margin = new Padding(4, 5, 4, 5);
            txtSueldo.Name = "txtSueldo";
            txtSueldo.Size = new Size(141, 31);
            txtSueldo.TabIndex = 4;
            txtSueldo.TextChanged += txtSueldo_TextChanged;
            // 
            // txtFechaNacimiento
            // 
            txtFechaNacimiento.Location = new Point(157, 300);
            txtFechaNacimiento.Margin = new Padding(4, 5, 4, 5);
            txtFechaNacimiento.Name = "txtFechaNacimiento";
            txtFechaNacimiento.Size = new Size(141, 31);
            txtFechaNacimiento.TabIndex = 5;
            // 
            // txtSueldoLiquido
            // 
            txtSueldoLiquido.Location = new Point(157, 348);
            txtSueldoLiquido.Margin = new Padding(4, 5, 4, 5);
            txtSueldoLiquido.Name = "txtSueldoLiquido";
            txtSueldoLiquido.Size = new Size(141, 31);
            txtSueldoLiquido.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(17, 427);
            btnGuardar.Margin = new Padding(4, 5, 4, 5);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(107, 38);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(170, 427);
            btnModificar.Margin = new Padding(4, 5, 4, 5);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(107, 38);
            btnModificar.TabIndex = 8;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(170, 513);
            btnLimpiar.Margin = new Padding(4, 5, 4, 5);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(107, 38);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // txtBuscarNacionalidad
            // 
            txtBuscarNacionalidad.Location = new Point(676, 49);
            txtBuscarNacionalidad.Margin = new Padding(4, 5, 4, 5);
            txtBuscarNacionalidad.Name = "txtBuscarNacionalidad";
            txtBuscarNacionalidad.Size = new Size(141, 31);
            txtBuscarNacionalidad.TabIndex = 11;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(676, 96);
            btnBuscar.Margin = new Padding(4, 5, 4, 5);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(107, 38);
            btnBuscar.TabIndex = 12;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(506, 345);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(497, 250);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 63);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(43, 25);
            label1.TabIndex = 14;
            label1.Text = "Rut:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 112);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(82, 25);
            label2.TabIndex = 15;
            label2.Text = "Nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 160);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(78, 25);
            label3.TabIndex = 16;
            label3.Text = "Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 208);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(115, 25);
            label4.TabIndex = 17;
            label4.Text = "Nacionalidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 257);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(67, 25);
            label5.TabIndex = 18;
            label5.Text = "Sueldo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1, 305);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(152, 25);
            label6.TabIndex = 19;
            label6.Text = "Fecha Nacimiento";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1, 353);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(131, 25);
            label7.TabIndex = 20;
            label7.Text = "Sueldo Liquido";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(451, 49);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(195, 25);
            label8.TabIndex = 21;
            label8.Text = "buscar por nacinalidad:";
            label8.Click += label8_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscarNacionalidad);
            Controls.Add(btnLimpiar);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(txtSueldoLiquido);
            Controls.Add(txtFechaNacimiento);
            Controls.Add(txtSueldo);
            Controls.Add(txtNacionalidad);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtRut);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtRut;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtNacionalidad;
        private TextBox txtSueldo;
        private TextBox txtFechaNacimiento;
        private TextBox txtSueldoLiquido;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnLimpiar;
        private TextBox txtBuscarNacionalidad;
        private Button btnBuscar;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}
