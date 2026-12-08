namespace Obligatorio_Presentacion
{
    partial class FrmTarifas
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
            lblFiltro = new Label();
            cboFiltroTipo = new ComboBox();
            dgvTarifas = new DataGridView();
            grpNueva = new GroupBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblPrecio = new Label();
            nudPrecio = new NumericUpDown();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblDiasDesde = new Label();
            nudDiasDesde = new NumericUpDown();
            chkDiasHasta = new CheckBox();
            nudDiasHasta = new NumericUpDown();
            lblTipoCliente = new Label();
            cboTipoCliente = new ComboBox();
            lblEvento = new Label();
            cboEvento = new ComboBox();
            lblAyuda = new Label();
            btnGuardar = new Button();
            grpCerrar = new GroupBox();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).BeginInit();
            grpNueva.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiasDesde).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiasHasta).BeginInit();
            grpCerrar.SuspendLayout();
            SuspendLayout();
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Location = new Point(12, 15);
            lblFiltro.Name = "lblFiltro";
            lblFiltro.Size = new Size(35, 15);
            lblFiltro.TabIndex = 0;
            lblFiltro.Text = "Tipo:";
            // 
            // cboFiltroTipo
            // 
            cboFiltroTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroTipo.Location = new Point(55, 12);
            cboFiltroTipo.Name = "cboFiltroTipo";
            cboFiltroTipo.Size = new Size(220, 23);
            cboFiltroTipo.TabIndex = 1;
            cboFiltroTipo.SelectedIndexChanged += CboFiltroTipo_SelectedIndexChanged;
            // 
            // dgvTarifas
            // 
            dgvTarifas.AllowUserToAddRows = false;
            dgvTarifas.AllowUserToDeleteRows = false;
            dgvTarifas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTarifas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTarifas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTarifas.Location = new Point(12, 45);
            dgvTarifas.MultiSelect = false;
            dgvTarifas.Name = "dgvTarifas";
            dgvTarifas.ReadOnly = true;
            dgvTarifas.RowHeadersVisible = false;
            dgvTarifas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTarifas.Size = new Size(620, 543);
            dgvTarifas.TabIndex = 2;
            // 
            // grpNueva
            // 
            grpNueva.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpNueva.Controls.Add(lblTipo);
            grpNueva.Controls.Add(cboTipo);
            grpNueva.Controls.Add(lblPrecio);
            grpNueva.Controls.Add(nudPrecio);
            grpNueva.Controls.Add(lblDesde);
            grpNueva.Controls.Add(dtpDesde);
            grpNueva.Controls.Add(lblDiasDesde);
            grpNueva.Controls.Add(nudDiasDesde);
            grpNueva.Controls.Add(chkDiasHasta);
            grpNueva.Controls.Add(nudDiasHasta);
            grpNueva.Controls.Add(lblTipoCliente);
            grpNueva.Controls.Add(cboTipoCliente);
            grpNueva.Controls.Add(lblEvento);
            grpNueva.Controls.Add(cboEvento);
            grpNueva.Controls.Add(lblAyuda);
            grpNueva.Controls.Add(btnGuardar);
            grpNueva.Location = new Point(645, 12);
            grpNueva.Name = "grpNueva";
            grpNueva.Size = new Size(343, 342);
            grpNueva.TabIndex = 3;
            grpNueva.TabStop = false;
            grpNueva.Text = "Nueva tarifa";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(15, 25);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(136, 15);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo de equipamiento:";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Location = new Point(15, 43);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(313, 23);
            cboTipo.TabIndex = 1;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(15, 73);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(117, 15);
            lblPrecio.TabIndex = 2;
            lblPrecio.Text = "Precio diario ($):";
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Location = new Point(15, 91);
            nudPrecio.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPrecio.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(150, 23);
            nudPrecio.TabIndex = 3;
            nudPrecio.ThousandsSeparator = true;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(175, 73);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(92, 15);
            lblDesde.TabIndex = 4;
            lblDesde.Text = "Vigente desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(175, 91);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(153, 23);
            dtpDesde.TabIndex = 5;
            // 
            // lblDiasDesde
            // 
            lblDiasDesde.AutoSize = true;
            lblDiasDesde.Location = new Point(15, 121);
            lblDiasDesde.Name = "lblDiasDesde";
            lblDiasDesde.Size = new Size(161, 15);
            lblDiasDesde.TabIndex = 6;
            lblDiasDesde.Text = "Desde (días de alquiler):";
            // 
            // nudDiasDesde
            // 
            nudDiasDesde.Location = new Point(15, 139);
            nudDiasDesde.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudDiasDesde.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDiasDesde.Name = "nudDiasDesde";
            nudDiasDesde.Size = new Size(150, 23);
            nudDiasDesde.TabIndex = 7;
            nudDiasDesde.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // chkDiasHasta
            // 
            chkDiasHasta.AutoSize = true;
            chkDiasHasta.Location = new Point(175, 120);
            chkDiasHasta.Name = "chkDiasHasta";
            chkDiasHasta.Size = new Size(108, 19);
            chkDiasHasta.TabIndex = 8;
            chkDiasHasta.Text = "Hasta (días):";
            chkDiasHasta.CheckedChanged += ChkDiasHasta_CheckedChanged;
            // 
            // nudDiasHasta
            // 
            nudDiasHasta.Enabled = false;
            nudDiasHasta.Location = new Point(175, 139);
            nudDiasHasta.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudDiasHasta.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDiasHasta.Name = "nudDiasHasta";
            nudDiasHasta.Size = new Size(153, 23);
            nudDiasHasta.TabIndex = 9;
            nudDiasHasta.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblTipoCliente
            // 
            lblTipoCliente.AutoSize = true;
            lblTipoCliente.Location = new Point(15, 169);
            lblTipoCliente.Name = "lblTipoCliente";
            lblTipoCliente.Size = new Size(186, 15);
            lblTipoCliente.TabIndex = 10;
            lblTipoCliente.Text = "Solo para el tipo de cliente:";
            // 
            // cboTipoCliente
            // 
            cboTipoCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoCliente.Location = new Point(15, 187);
            cboTipoCliente.Name = "cboTipoCliente";
            cboTipoCliente.Size = new Size(313, 23);
            cboTipoCliente.TabIndex = 11;
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.Location = new Point(15, 217);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(180, 15);
            lblEvento.TabIndex = 12;
            lblEvento.Text = "Solo para el tipo de evento:";
            // 
            // cboEvento
            // 
            cboEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEvento.Location = new Point(15, 235);
            cboEvento.Name = "cboEvento";
            cboEvento.Size = new Size(313, 23);
            cboEvento.TabIndex = 13;
            // 
            // lblAyuda
            // 
            lblAyuda.Location = new Point(15, 266);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(313, 30);
            lblAyuda.TabIndex = 14;
            lblAyuda.Text = "Si no elige condiciones, la tarifa aplica a todos. Cuando varias aplican, se usa la más específica.";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(15, 299);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(313, 30);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar tarifa";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // grpCerrar
            // 
            grpCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpCerrar.Controls.Add(lblHasta);
            grpCerrar.Controls.Add(dtpHasta);
            grpCerrar.Controls.Add(btnCerrar);
            grpCerrar.Location = new Point(645, 364);
            grpCerrar.Name = "grpCerrar";
            grpCerrar.Size = new Size(343, 85);
            grpCerrar.TabIndex = 4;
            grpCerrar.TabStop = false;
            grpCerrar.Text = "Cerrar la vigencia de la tarifa seleccionada";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(15, 25);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(92, 15);
            lblHasta.TabIndex = 0;
            lblHasta.Text = "Vigente hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(15, 43);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(150, 23);
            dtpHasta.TabIndex = 1;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(175, 41);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(153, 27);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar vigencia";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += BtnCerrar_Click;
            // 
            // FrmTarifas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(grpCerrar);
            Controls.Add(grpNueva);
            Controls.Add(dgvTarifas);
            Controls.Add(cboFiltroTipo);
            Controls.Add(lblFiltro);
            Name = "FrmTarifas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tarifas";
            ((System.ComponentModel.ISupportInitialize)dgvTarifas).EndInit();
            grpNueva.ResumeLayout(false);
            grpNueva.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiasDesde).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiasHasta).EndInit();
            grpCerrar.ResumeLayout(false);
            grpCerrar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFiltro;
        private ComboBox cboFiltroTipo;
        private DataGridView dgvTarifas;
        private GroupBox grpNueva;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblPrecio;
        private NumericUpDown nudPrecio;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblDiasDesde;
        private NumericUpDown nudDiasDesde;
        private CheckBox chkDiasHasta;
        private NumericUpDown nudDiasHasta;
        private Label lblTipoCliente;
        private ComboBox cboTipoCliente;
        private Label lblEvento;
        private ComboBox cboEvento;
        private Label lblAyuda;
        private Button btnGuardar;
        private GroupBox grpCerrar;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnCerrar;
    }
}
