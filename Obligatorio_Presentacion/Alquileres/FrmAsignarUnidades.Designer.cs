namespace Obligatorio_Presentacion
{
    partial class FrmAsignarUnidades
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
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblFaltan = new Label();
            lblLibres = new Label();
            clbUnidades = new CheckedListBox();
            btnAsignar = new Button();
            btnCerrar = new Button();
            SuspendLayout();
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(20, 20);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(136, 15);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo de equipamiento:";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Location = new Point(20, 38);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(420, 23);
            cboTipo.TabIndex = 1;
            cboTipo.SelectedIndexChanged += CboTipo_SelectedIndexChanged;
            // 
            // lblFaltan
            // 
            lblFaltan.Location = new Point(20, 70);
            lblFaltan.Name = "lblFaltan";
            lblFaltan.Size = new Size(420, 20);
            lblFaltan.TabIndex = 2;
            lblFaltan.Text = "";
            // 
            // lblLibres
            // 
            lblLibres.AutoSize = true;
            lblLibres.Location = new Point(20, 95);
            lblLibres.Name = "lblLibres";
            lblLibres.Size = new Size(287, 15);
            lblLibres.TabIndex = 3;
            lblLibres.Text = "Unidades libres para las fechas del alquiler:";
            // 
            // clbUnidades
            // 
            clbUnidades.CheckOnClick = true;
            clbUnidades.FormattingEnabled = true;
            clbUnidades.Location = new Point(20, 113);
            clbUnidades.Name = "clbUnidades";
            clbUnidades.Size = new Size(420, 220);
            clbUnidades.TabIndex = 4;
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(230, 345);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(100, 30);
            btnAsignar.TabIndex = 5;
            btnAsignar.Text = "Asignar";
            btnAsignar.UseVisualStyleBackColor = true;
            btnAsignar.Click += BtnAsignar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(340, 345);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += BtnCerrar_Click;
            // 
            // FrmAsignarUnidades
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCerrar;
            ClientSize = new Size(460, 390);
            Controls.Add(btnCerrar);
            Controls.Add(btnAsignar);
            Controls.Add(clbUnidades);
            Controls.Add(lblLibres);
            Controls.Add(lblFaltan);
            Controls.Add(cboTipo);
            Controls.Add(lblTipo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAsignarUnidades";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Asignar unidades";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblFaltan;
        private Label lblLibres;
        private CheckedListBox clbUnidades;
        private Button btnAsignar;
        private Button btnCerrar;
    }
}
