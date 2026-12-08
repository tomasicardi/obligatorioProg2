namespace Obligatorio_Presentacion
{
    partial class FrmReportes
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
            lblReporte = new Label();
            cboReporte = new ComboBox();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            chkSoloConSaldo = new CheckBox();
            btnGenerar = new Button();
            dgvReporte = new DataGridView();
            lblPie = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // lblReporte
            // 
            lblReporte.AutoSize = true;
            lblReporte.Location = new Point(12, 15);
            lblReporte.Name = "lblReporte";
            lblReporte.Size = new Size(54, 15);
            lblReporte.TabIndex = 0;
            lblReporte.Text = "Reporte:";
            // 
            // cboReporte
            // 
            cboReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            cboReporte.Location = new Point(70, 12);
            cboReporte.Name = "cboReporte";
            cboReporte.Size = new Size(320, 23);
            cboReporte.TabIndex = 1;
            cboReporte.SelectedIndexChanged += CboReporte_SelectedIndexChanged;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(405, 15);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(41, 15);
            lblDesde.TabIndex = 2;
            lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(450, 12);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(120, 23);
            dtpDesde.TabIndex = 3;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(585, 15);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(41, 15);
            lblHasta.TabIndex = 4;
            lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(630, 12);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(120, 23);
            dtpHasta.TabIndex = 5;
            // 
            // chkSoloConSaldo
            // 
            chkSoloConSaldo.AutoSize = true;
            chkSoloConSaldo.Location = new Point(765, 14);
            chkSoloConSaldo.Name = "chkSoloConSaldo";
            chkSoloConSaldo.Size = new Size(115, 19);
            chkSoloConSaldo.TabIndex = 6;
            chkSoloConSaldo.Text = "Solo con saldo";
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(880, 11);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(108, 25);
            btnGenerar.TabIndex = 7;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += BtnGenerar_Click;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReporte.Location = new Point(12, 45);
            dgvReporte.MultiSelect = false;
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.Size = new Size(976, 515);
            dgvReporte.TabIndex = 8;
            // 
            // lblPie
            // 
            lblPie.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblPie.Location = new Point(12, 570);
            lblPie.Name = "lblPie";
            lblPie.Size = new Size(976, 20);
            lblPie.TabIndex = 9;
            lblPie.Text = "";
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(lblPie);
            Controls.Add(dgvReporte);
            Controls.Add(btnGenerar);
            Controls.Add(chkSoloConSaldo);
            Controls.Add(dtpHasta);
            Controls.Add(lblHasta);
            Controls.Add(dtpDesde);
            Controls.Add(lblDesde);
            Controls.Add(cboReporte);
            Controls.Add(lblReporte);
            Name = "FrmReportes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reportes";
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReporte;
        private ComboBox cboReporte;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private CheckBox chkSoloConSaldo;
        private Button btnGenerar;
        private DataGridView dgvReporte;
        private Label lblPie;
    }
}
