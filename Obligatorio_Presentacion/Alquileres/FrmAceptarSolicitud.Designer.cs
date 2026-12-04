namespace Obligatorio_Presentacion
{
    partial class FrmAceptarSolicitud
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
            lblResumen = new Label();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            btnVerificar = new Button();
            dgvDisponibilidad = new DataGridView();
            lblResultado = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDisponibilidad).BeginInit();
            SuspendLayout();
            // 
            // lblResumen
            // 
            lblResumen.Location = new Point(20, 15);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(520, 60);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Solicitud";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(20, 90);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(98, 15);
            lblDesde.TabIndex = 1;
            lblDesde.Text = "Alquiler desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(130, 87);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(140, 23);
            dtpDesde.TabIndex = 2;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(285, 90);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(41, 15);
            lblHasta.TabIndex = 3;
            lblHasta.Text = "hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(335, 87);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(140, 23);
            dtpHasta.TabIndex = 4;
            // 
            // btnVerificar
            // 
            btnVerificar.Location = new Point(20, 125);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(200, 28);
            btnVerificar.TabIndex = 5;
            btnVerificar.Text = "Verificar disponibilidad";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += BtnVerificar_Click;
            // 
            // dgvDisponibilidad
            // 
            dgvDisponibilidad.AllowUserToAddRows = false;
            dgvDisponibilidad.AllowUserToDeleteRows = false;
            dgvDisponibilidad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDisponibilidad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDisponibilidad.Location = new Point(20, 163);
            dgvDisponibilidad.MultiSelect = false;
            dgvDisponibilidad.Name = "dgvDisponibilidad";
            dgvDisponibilidad.ReadOnly = true;
            dgvDisponibilidad.RowHeadersVisible = false;
            dgvDisponibilidad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDisponibilidad.Size = new Size(520, 180);
            dgvDisponibilidad.TabIndex = 6;
            // 
            // lblResultado
            // 
            lblResultado.Location = new Point(20, 350);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(520, 20);
            lblResultado.TabIndex = 7;
            lblResultado.Text = "";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(330, 378);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(100, 30);
            btnAceptar.TabIndex = 8;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += BtnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(440, 378);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // FrmAceptarSolicitud
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(560, 420);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(lblResultado);
            Controls.Add(dgvDisponibilidad);
            Controls.Add(btnVerificar);
            Controls.Add(dtpHasta);
            Controls.Add(lblHasta);
            Controls.Add(dtpDesde);
            Controls.Add(lblDesde);
            Controls.Add(lblResumen);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAceptarSolicitud";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Aceptar solicitud";
            ((System.ComponentModel.ISupportInitialize)dgvDisponibilidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResumen;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnVerificar;
        private DataGridView dgvDisponibilidad;
        private Label lblResultado;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}
