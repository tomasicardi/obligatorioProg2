namespace Obligatorio_Presentacion
{
    partial class FrmEntrega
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
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblModalidad = new Label();
            cboModalidad = new ComboBox();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 20);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(85, 15);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha y hora:";
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(150, 17);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(180, 23);
            dtpFecha.TabIndex = 1;
            // 
            // lblModalidad
            // 
            lblModalidad.AutoSize = true;
            lblModalidad.Location = new Point(20, 55);
            lblModalidad.Name = "lblModalidad";
            lblModalidad.Size = new Size(67, 15);
            lblModalidad.TabIndex = 2;
            lblModalidad.Text = "Modalidad:";
            // 
            // cboModalidad
            // 
            cboModalidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboModalidad.Location = new Point(150, 52);
            cboModalidad.Name = "cboModalidad";
            cboModalidad.Size = new Size(250, 23);
            cboModalidad.TabIndex = 3;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(20, 90);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(92, 15);
            lblObservaciones.TabIndex = 4;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(20, 108);
            txtObservaciones.MaxLength = 200;
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(380, 60);
            txtObservaciones.TabIndex = 5;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(190, 185);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(100, 30);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += BtnRegistrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(300, 185);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // FrmEntrega
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(420, 230);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(cboModalidad);
            Controls.Add(lblModalidad);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEntrega";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar entrega";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblModalidad;
        private ComboBox cboModalidad;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Button btnRegistrar;
        private Button btnCancelar;
    }
}
