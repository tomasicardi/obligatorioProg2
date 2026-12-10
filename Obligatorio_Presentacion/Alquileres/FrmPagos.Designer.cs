namespace Obligatorio_Presentacion
{
    partial class FrmPagos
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
            dgvPagos = new DataGridView();
            grpNuevo = new GroupBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblMonto = new Label();
            nudMonto = new NumericUpDown();
            btnRegistrar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            grpNuevo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonto).BeginInit();
            SuspendLayout();
            // 
            // lblResumen
            // 
            lblResumen.Location = new Point(20, 15);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(480, 75);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "";
            // 
            // dgvPagos
            // 
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.AllowUserToDeleteRows = false;
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(20, 95);
            dgvPagos.MultiSelect = false;
            dgvPagos.Name = "dgvPagos";
            dgvPagos.ReadOnly = true;
            dgvPagos.RowHeadersVisible = false;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.Size = new Size(480, 200);
            dgvPagos.TabIndex = 1;
            // 
            // grpNuevo
            // 
            grpNuevo.Controls.Add(lblFecha);
            grpNuevo.Controls.Add(dtpFecha);
            grpNuevo.Controls.Add(lblMonto);
            grpNuevo.Controls.Add(nudMonto);
            grpNuevo.Controls.Add(btnRegistrar);
            grpNuevo.Location = new Point(20, 305);
            grpNuevo.Name = "grpNuevo";
            grpNuevo.Size = new Size(480, 95);
            grpNuevo.TabIndex = 2;
            grpNuevo.TabStop = false;
            grpNuevo.Text = "Registrar pago";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(15, 28);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(70, 25);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(130, 23);
            dtpFecha.TabIndex = 1;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(215, 28);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(67, 15);
            lblMonto.TabIndex = 2;
            lblMonto.Text = "Monto ($):";
            // 
            // nudMonto
            // 
            nudMonto.DecimalPlaces = 2;
            nudMonto.Location = new Point(285, 25);
            nudMonto.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudMonto.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudMonto.Name = "nudMonto";
            nudMonto.Size = new Size(180, 23);
            nudMonto.TabIndex = 3;
            nudMonto.ThousandsSeparator = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(15, 58);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(450, 28);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar pago";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += BtnRegistrar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(400, 410);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += BtnCerrar_Click;
            // 
            // FrmPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCerrar;
            ClientSize = new Size(520, 450);
            Controls.Add(btnCerrar);
            Controls.Add(grpNuevo);
            Controls.Add(dgvPagos);
            Controls.Add(lblResumen);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPagos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Pagos de la contratación";
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            grpNuevo.ResumeLayout(false);
            grpNuevo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResumen;
        private DataGridView dgvPagos;
        private GroupBox grpNuevo;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblMonto;
        private NumericUpDown nudMonto;
        private Button btnRegistrar;
        private Button btnCerrar;
    }
}
