namespace PJgestion_Empleados.Presentacion
{
    partial class frmempleados
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmempleados));
            btncancelar = new Panel();
            btneliinar = new Button();
            pictureBox1 = new PictureBox();
            btnnuevo = new Button();
            btnreporte = new Button();
            btnactualizar = new Button();
            btneliminar = new Button();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            dtpFechaNacimiento = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtnombre = new TextBox();
            txtdireccion = new TextBox();
            txttelefono = new TextBox();
            cmbdepartamento = new TextBox();
            txtbuscar = new TextBox();
            txtsalario = new TextBox();
            cmbcargo = new TextBox();
            label9 = new Label();
            dgvlista = new DataGridView();
            btnguardar = new Button();
            btnCancel = new Button();
            button4 = new Button();
            btncancelar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvlista).BeginInit();
            SuspendLayout();
            // 
            // btncancelar
            // 
            btncancelar.BackColor = Color.Red;
            btncancelar.Controls.Add(btneliinar);
            btncancelar.Controls.Add(pictureBox1);
            btncancelar.Controls.Add(btnnuevo);
            btncancelar.Controls.Add(btnreporte);
            btncancelar.Controls.Add(btnactualizar);
            btncancelar.Controls.Add(btneliminar);
            btncancelar.Dock = DockStyle.Right;
            btncancelar.Location = new Point(1145, 0);
            btncancelar.Margin = new Padding(4, 3, 4, 3);
            btncancelar.Name = "btncancelar";
            btncancelar.Size = new Size(235, 903);
            btncancelar.TabIndex = 0;
            btncancelar.Paint += btncancelar_Paint;
            // 
            // btneliinar
            // 
            btneliinar.BackColor = Color.Fuchsia;
            btneliinar.FlatAppearance.BorderSize = 0;
            btneliinar.FlatStyle = FlatStyle.Flat;
            btneliinar.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btneliinar.Image = (Image)resources.GetObject("btneliinar.Image");
            btneliinar.ImageAlign = ContentAlignment.MiddleRight;
            btneliinar.Location = new Point(16, 740);
            btneliinar.Margin = new Padding(4, 3, 4, 3);
            btneliinar.Name = "btneliinar";
            btneliinar.Size = new Size(206, 71);
            btneliinar.TabIndex = 7;
            btneliinar.Text = "Salir";
            btneliinar.TextAlign = ContentAlignment.MiddleLeft;
            btneliinar.UseVisualStyleBackColor = false;
            btneliinar.Click += btneliinar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.trabajo_en_equipo;
            pictureBox1.Location = new Point(16, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(216, 155);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnnuevo
            // 
            btnnuevo.BackColor = Color.FromArgb(255, 128, 0);
            btnnuevo.FlatAppearance.BorderSize = 0;
            btnnuevo.FlatStyle = FlatStyle.Flat;
            btnnuevo.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnnuevo.Image = (Image)resources.GetObject("btnnuevo.Image");
            btnnuevo.ImageAlign = ContentAlignment.MiddleRight;
            btnnuevo.Location = new Point(16, 202);
            btnnuevo.Margin = new Padding(4, 3, 4, 3);
            btnnuevo.Name = "btnnuevo";
            btnnuevo.Size = new Size(206, 71);
            btnnuevo.TabIndex = 2;
            btnnuevo.Text = "nuevo";
            btnnuevo.TextAlign = ContentAlignment.MiddleLeft;
            btnnuevo.UseVisualStyleBackColor = false;
            btnnuevo.Click += btnnuevo_Click;
            // 
            // btnreporte
            // 
            btnreporte.BackColor = Color.Cyan;
            btnreporte.FlatAppearance.BorderSize = 0;
            btnreporte.FlatStyle = FlatStyle.Flat;
            btnreporte.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnreporte.Image = Properties.Resources.informe;
            btnreporte.ImageAlign = ContentAlignment.MiddleRight;
            btnreporte.Location = new Point(16, 514);
            btnreporte.Margin = new Padding(4, 3, 4, 3);
            btnreporte.Name = "btnreporte";
            btnreporte.Size = new Size(206, 71);
            btnreporte.TabIndex = 5;
            btnreporte.Text = "reporte";
            btnreporte.TextAlign = ContentAlignment.MiddleLeft;
            btnreporte.UseVisualStyleBackColor = false;
            btnreporte.Click += btnreporte_Click;
            // 
            // btnactualizar
            // 
            btnactualizar.BackColor = Color.Yellow;
            btnactualizar.FlatAppearance.BorderSize = 0;
            btnactualizar.FlatStyle = FlatStyle.Flat;
            btnactualizar.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnactualizar.Image = (Image)resources.GetObject("btnactualizar.Image");
            btnactualizar.ImageAlign = ContentAlignment.MiddleRight;
            btnactualizar.Location = new Point(16, 306);
            btnactualizar.Margin = new Padding(4, 3, 4, 3);
            btnactualizar.Name = "btnactualizar";
            btnactualizar.Size = new Size(206, 71);
            btnactualizar.TabIndex = 3;
            btnactualizar.Text = "actualizar";
            btnactualizar.TextAlign = ContentAlignment.MiddleLeft;
            btnactualizar.UseVisualStyleBackColor = false;
            // 
            // btneliminar
            // 
            btneliminar.BackColor = Color.Lime;
            btneliminar.FlatAppearance.BorderSize = 0;
            btneliminar.FlatStyle = FlatStyle.Flat;
            btneliminar.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btneliminar.Image = (Image)resources.GetObject("btneliminar.Image");
            btneliminar.ImageAlign = ContentAlignment.MiddleRight;
            btneliminar.Location = new Point(16, 410);
            btneliminar.Margin = new Padding(4, 3, 4, 3);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(206, 71);
            btneliminar.TabIndex = 4;
            btneliminar.Text = "eliminar";
            btneliminar.TextAlign = ContentAlignment.MiddleLeft;
            btneliminar.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Red;
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1145, 168);
            panel2.TabIndex = 1;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.empleo;
            pictureBox2.Location = new Point(3, 60);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(116, 93);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 48F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(97, 41);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(979, 112);
            label1.TabIndex = 2;
            label1.Text = "Gestion de empleados";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(84, 202);
            label2.Name = "label2";
            label2.Size = new Size(108, 28);
            label2.TabIndex = 2;
            label2.Text = "Nombre:";
            label2.Click += label2_Click;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(830, 196);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(299, 36);
            dtpFechaNacimiento.TabIndex = 3;
            dtpFechaNacimiento.ValueChanged += dtpnac_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 253);
            label3.Name = "label3";
            label3.Size = new Size(126, 28);
            label3.TabIndex = 4;
            label3.Text = "Direccion:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(77, 303);
            label4.Name = "label4";
            label4.Size = new Size(115, 28);
            label4.TabIndex = 5;
            label4.Text = "Telefono:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 351);
            label5.Name = "label5";
            label5.Size = new Size(180, 28);
            label5.TabIndex = 6;
            label5.Text = "Departamento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(97, 468);
            label6.Name = "label6";
            label6.Size = new Size(95, 28);
            label6.TabIndex = 7;
            label6.Text = "Buscar:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(580, 303);
            label7.Name = "label7";
            label7.Size = new Size(97, 28);
            label7.TabIndex = 8;
            label7.Text = "Salario:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(594, 356);
            label8.Name = "label8";
            label8.Size = new Size(83, 28);
            label8.TabIndex = 9;
            label8.Text = "Cargo:";
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(209, 194);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(349, 36);
            txtnombre.TabIndex = 10;
            // 
            // txtdireccion
            // 
            txtdireccion.Location = new Point(209, 245);
            txtdireccion.Name = "txtdireccion";
            txtdireccion.Size = new Size(885, 36);
            txtdireccion.TabIndex = 11;
            // 
            // txttelefono
            // 
            txttelefono.Location = new Point(208, 295);
            txttelefono.Name = "txttelefono";
            txttelefono.Size = new Size(350, 36);
            txttelefono.TabIndex = 12;
            // 
            // cmbdepartamento
            // 
            cmbdepartamento.Location = new Point(208, 348);
            cmbdepartamento.Name = "cmbdepartamento";
            cmbdepartamento.Size = new Size(350, 36);
            cmbdepartamento.TabIndex = 13;
            cmbdepartamento.TextChanged += textBox4_TextChanged;
            // 
            // txtbuscar
            // 
            txtbuscar.Location = new Point(209, 478);
            txtbuscar.Name = "txtbuscar";
            txtbuscar.Size = new Size(839, 36);
            txtbuscar.TabIndex = 14;
            // 
            // txtsalario
            // 
            txtsalario.Location = new Point(686, 295);
            txtsalario.Name = "txtsalario";
            txtsalario.Size = new Size(408, 36);
            txtsalario.TabIndex = 15;
            // 
            // cmbcargo
            // 
            cmbcargo.Location = new Point(686, 348);
            cmbcargo.Name = "cmbcargo";
            cmbcargo.Size = new Size(408, 36);
            cmbcargo.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(580, 202);
            label9.Name = "label9";
            label9.Size = new Size(244, 28);
            label9.TabIndex = 17;
            label9.Text = "Fecha de nacimiento:";
            label9.Click += label9_Click;
            // 
            // dgvlista
            // 
            dgvlista.AllowUserToAddRows = false;
            dgvlista.AllowUserToDeleteRows = false;
            dgvlista.AllowUserToOrderColumns = true;
            dgvlista.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvlista.Location = new Point(35, 560);
            dgvlista.Name = "dgvlista";
            dgvlista.ReadOnly = true;
            dgvlista.RowHeadersWidth = 62;
            dgvlista.Size = new Size(1059, 283);
            dgvlista.TabIndex = 21;
            dgvlista.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnguardar
            // 
            btnguardar.BackColor = Color.FromArgb(0, 192, 0);
            btnguardar.FlatAppearance.BorderSize = 0;
            btnguardar.FlatStyle = FlatStyle.Flat;
            btnguardar.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnguardar.Image = (Image)resources.GetObject("btnguardar.Image");
            btnguardar.ImageAlign = ContentAlignment.MiddleRight;
            btnguardar.Location = new Point(208, 401);
            btnguardar.Margin = new Padding(4, 3, 4, 3);
            btnguardar.Name = "btnguardar";
            btnguardar.Size = new Size(206, 58);
            btnguardar.TabIndex = 7;
            btnguardar.Text = "Guardar";
            btnguardar.TextAlign = ContentAlignment.MiddleLeft;
            btnguardar.UseVisualStyleBackColor = false;
            btnguardar.Click += button1_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(192, 0, 0);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Image = (Image)resources.GetObject("btnCancel.Image");
            btnCancel.ImageAlign = ContentAlignment.MiddleRight;
            btnCancel.Location = new Point(453, 401);
            btnCancel.Margin = new Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(206, 58);
            btnCancel.TabIndex = 22;
            btnCancel.Text = "Cancelar";
            btnCancel.TextAlign = ContentAlignment.MiddleLeft;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += button2_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Lime;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Cambria", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(1055, 478);
            button4.Margin = new Padding(4, 3, 4, 3);
            button4.Name = "button4";
            button4.Size = new Size(39, 36);
            button4.TabIndex = 23;
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // frmempleados
            // 
            AutoScaleDimensions = new SizeF(14F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1380, 903);
            Controls.Add(button4);
            Controls.Add(btnCancel);
            Controls.Add(btnguardar);
            Controls.Add(dgvlista);
            Controls.Add(label9);
            Controls.Add(cmbcargo);
            Controls.Add(txtsalario);
            Controls.Add(txtbuscar);
            Controls.Add(cmbdepartamento);
            Controls.Add(txttelefono);
            Controls.Add(txtdireccion);
            Controls.Add(txtnombre);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(btncancelar);
            Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmempleados";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmempleados";
            Load += frmempleados_Load;
            btncancelar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvlista).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel btncancelar;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private DateTimePicker dtpFechaNacimiento;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtnombre;
        private TextBox txtdireccion;
        private TextBox txttelefono;
        private TextBox cmbdepartamento;
        private TextBox txtbuscar;
        private TextBox txtsalario;
        private TextBox cmbcargo;
        private Label label9;
        private DataGridView dgvlista;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button btnguardar;
        private Button btnCancel;
        private Button btneliinar;
        private Button btnnuevo;
        private Button btnreporte;
        private Button btnactualizar;
        private Button btneliminar;
        private Button button4;
    }
}