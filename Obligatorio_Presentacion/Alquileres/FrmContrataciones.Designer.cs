namespace Obligatorio_Presentacion
{
    partial class FrmContrataciones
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
            lblCliente = new Label();
            cboCliente = new ComboBox();
            btnBuscar = new Button();
            dgvContrataciones = new DataGridView();
            lblDetalle = new Label();
            lblItems = new Label();
            dgvItems = new DataGridView();
            lblAsignaciones = new Label();
            dgvAsignaciones = new DataGridView();
            btnAsignar = new Button();
            btnPreparar = new Button();
            btnSustituir = new Button();
            btnEntrega = new Button();
            btnDevolucion = new Button();
            btnPagos = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).BeginInit();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(12, 15);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(54, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Location = new Point(70, 12);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(250, 23);
            cboCliente.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(330, 11);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 25);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += BtnBuscar_Click;
            // 
            // dgvContrataciones
            // 
            dgvContrataciones.AllowUserToAddRows = false;
            dgvContrataciones.AllowUserToDeleteRows = false;
            dgvContrataciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvContrataciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContrataciones.Location = new Point(12, 45);
            dgvContrataciones.MultiSelect = false;
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.ReadOnly = true;
            dgvContrataciones.RowHeadersVisible = false;
            dgvContrataciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContrataciones.Size = new Size(600, 553);
            dgvContrataciones.TabIndex = 3;
            dgvContrataciones.SelectionChanged += DgvContrataciones_SelectionChanged;
            // 
            // lblDetalle
            // 
            lblDetalle.Location = new Point(625, 45);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(463, 60);
            lblDetalle.TabIndex = 4;
            lblDetalle.Text = "";
            // 
            // lblItems
            // 
            lblItems.AutoSize = true;
            lblItems.Location = new Point(625, 110);
            lblItems.Name = "lblItems";
            lblItems.Size = new Size(155, 15);
            lblItems.TabIndex = 5;
            lblItems.Text = "Equipamiento contratado:";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(625, 128);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(463, 140);
            dgvItems.TabIndex = 6;
            // 
            // lblAsignaciones
            // 
            lblAsignaciones.AutoSize = true;
            lblAsignaciones.Location = new Point(625, 278);
            lblAsignaciones.Name = "lblAsignaciones";
            lblAsignaciones.Size = new Size(123, 15);
            lblAsignaciones.TabIndex = 7;
            lblAsignaciones.Text = "Unidades asignadas:";
            // 
            // dgvAsignaciones
            // 
            dgvAsignaciones.AllowUserToAddRows = false;
            dgvAsignaciones.AllowUserToDeleteRows = false;
            dgvAsignaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAsignaciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsignaciones.Location = new Point(625, 296);
            dgvAsignaciones.MultiSelect = false;
            dgvAsignaciones.Name = "dgvAsignaciones";
            dgvAsignaciones.ReadOnly = true;
            dgvAsignaciones.RowHeadersVisible = false;
            dgvAsignaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAsignaciones.Size = new Size(463, 160);
            dgvAsignaciones.TabIndex = 8;
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(625, 466);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(150, 30);
            btnAsignar.TabIndex = 9;
            btnAsignar.Text = "Asignar unidades";
            btnAsignar.UseVisualStyleBackColor = true;
            btnAsignar.Click += BtnAsignar_Click;
            // 
            // btnPreparar
            // 
            btnPreparar.Location = new Point(781, 466);
            btnPreparar.Name = "btnPreparar";
            btnPreparar.Size = new Size(150, 30);
            btnPreparar.TabIndex = 10;
            btnPreparar.Text = "Iniciar preparación";
            btnPreparar.UseVisualStyleBackColor = true;
            btnPreparar.Click += BtnPreparar_Click;
            // 
            // btnSustituir
            // 
            btnSustituir.Location = new Point(937, 466);
            btnSustituir.Name = "btnSustituir";
            btnSustituir.Size = new Size(150, 30);
            btnSustituir.TabIndex = 11;
            btnSustituir.Text = "Sustituir unidad";
            btnSustituir.UseVisualStyleBackColor = true;
            btnSustituir.Click += BtnSustituir_Click;
            // 
            // btnEntrega
            // 
            btnEntrega.Location = new Point(625, 502);
            btnEntrega.Name = "btnEntrega";
            btnEntrega.Size = new Size(150, 30);
            btnEntrega.TabIndex = 12;
            btnEntrega.Text = "Registrar entrega";
            btnEntrega.UseVisualStyleBackColor = true;
            btnEntrega.Click += BtnEntrega_Click;
            // 
            // btnDevolucion
            // 
            btnDevolucion.Location = new Point(781, 502);
            btnDevolucion.Name = "btnDevolucion";
            btnDevolucion.Size = new Size(150, 30);
            btnDevolucion.TabIndex = 13;
            btnDevolucion.Text = "Registrar devolución";
            btnDevolucion.UseVisualStyleBackColor = true;
            btnDevolucion.Click += BtnDevolucion_Click;
            // 
            // btnPagos
            // 
            btnPagos.Location = new Point(937, 502);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(150, 30);
            btnPagos.TabIndex = 14;
            btnPagos.Text = "Pagos";
            btnPagos.UseVisualStyleBackColor = true;
            btnPagos.Click += BtnPagos_Click;
            // 
            // FrmContrataciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 610);
            Controls.Add(btnPagos);
            Controls.Add(btnDevolucion);
            Controls.Add(btnEntrega);
            Controls.Add(btnSustituir);
            Controls.Add(btnPreparar);
            Controls.Add(btnAsignar);
            Controls.Add(dgvAsignaciones);
            Controls.Add(lblAsignaciones);
            Controls.Add(dgvItems);
            Controls.Add(lblItems);
            Controls.Add(lblDetalle);
            Controls.Add(dgvContrataciones);
            Controls.Add(btnBuscar);
            Controls.Add(cboCliente);
            Controls.Add(lblCliente);
            Name = "FrmContrataciones";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Contrataciones";
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsignaciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private ComboBox cboCliente;
        private Button btnBuscar;
        private DataGridView dgvContrataciones;
        private Label lblDetalle;
        private Label lblItems;
        private DataGridView dgvItems;
        private Label lblAsignaciones;
        private DataGridView dgvAsignaciones;
        private Button btnAsignar;
        private Button btnPreparar;
        private Button btnSustituir;
        private Button btnEntrega;
        private Button btnDevolucion;
        private Button btnPagos;
    }
}
