namespace Obligatorio_Presentacion
{
    partial class FrmSustituirUnidad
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
            lblActual = new Label();
            cboActual = new ComboBox();
            lblNueva = new Label();
            cboNueva = new ComboBox();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            lblEstado = new Label();
            cboEstadoAnterior = new ComboBox();
            btnSustituir = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblActual
            // 
            lblActual.AutoSize = true;
            lblActual.Location = new Point(20, 20);
            lblActual.Name = "lblActual";
            lblActual.Size = new Size(123, 15);
            lblActual.TabIndex = 0;
            lblActual.Text = "Unidad a sustituir:";
            // 
            // cboActual
            // 
            cboActual.DropDownStyle = ComboBoxStyle.DropDownList;
            cboActual.Location = new Point(20, 38);
            cboActual.Name = "cboActual";
            cboActual.Size = new Size(420, 23);
            cboActual.TabIndex = 1;
            cboActual.SelectedIndexChanged += CboActual_SelectedIndexChanged;
            // 
            // lblNueva
            // 
            lblNueva.AutoSize = true;
            lblNueva.Location = new Point(20, 70);
            lblNueva.Name = "lblNueva";
            lblNueva.Size = new Size(243, 15);
            lblNueva.TabIndex = 2;
            lblNueva.Text = "Unidad nueva (libre y del mismo tipo):";
            // 
            // cboNueva
            // 
            cboNueva.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNueva.Location = new Point(20, 88);
            cboNueva.Name = "cboNueva";
            cboNueva.Size = new Size(420, 23);
            cboNueva.TabIndex = 3;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(20, 120);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(48, 15);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo:";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(20, 138);
            txtMotivo.MaxLength = 100;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(420, 23);
            txtMotivo.TabIndex = 5;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(20, 170);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(180, 15);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "La unidad que se saca queda:";
            // 
            // cboEstadoAnterior
            // 
            cboEstadoAnterior.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoAnterior.Location = new Point(20, 188);
            cboEstadoAnterior.Name = "cboEstadoAnterior";
            cboEstadoAnterior.Size = new Size(200, 23);
            cboEstadoAnterior.TabIndex = 7;
            // 
            // btnSustituir
            // 
            btnSustituir.Location = new Point(230, 240);
            btnSustituir.Name = "btnSustituir";
            btnSustituir.Size = new Size(100, 30);
            btnSustituir.TabIndex = 8;
            btnSustituir.Text = "Sustituir";
            btnSustituir.UseVisualStyleBackColor = true;
            btnSustituir.Click += BtnSustituir_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(340, 240);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // FrmSustituirUnidad
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(460, 285);
            Controls.Add(btnCancelar);
            Controls.Add(btnSustituir);
            Controls.Add(cboEstadoAnterior);
            Controls.Add(lblEstado);
            Controls.Add(txtMotivo);
            Controls.Add(lblMotivo);
            Controls.Add(cboNueva);
            Controls.Add(lblNueva);
            Controls.Add(cboActual);
            Controls.Add(lblActual);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSustituirUnidad";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sustituir unidad";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblActual;
        private ComboBox cboActual;
        private Label lblNueva;
        private ComboBox cboNueva;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Label lblEstado;
        private ComboBox cboEstadoAnterior;
        private Button btnSustituir;
        private Button btnCancelar;
    }
}
