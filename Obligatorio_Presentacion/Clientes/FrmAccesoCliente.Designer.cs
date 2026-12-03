namespace Obligatorio_Presentacion
{
    partial class FrmAccesoCliente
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
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            txtContrasena = new TextBox();
            lblRepetir = new Label();
            txtRepetir = new TextBox();
            btnCrear = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.Location = new Point(20, 20);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(320, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 60);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(54, 15);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(130, 57);
            txtUsuario.MaxLength = 30;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(200, 23);
            txtUsuario.TabIndex = 2;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(20, 95);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(73, 15);
            lblContrasena.TabIndex = 3;
            lblContrasena.Text = "Contraseña:";
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(130, 92);
            txtContrasena.MaxLength = 50;
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(200, 23);
            txtContrasena.TabIndex = 4;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // lblRepetir
            // 
            lblRepetir.AutoSize = true;
            lblRepetir.Location = new Point(20, 130);
            lblRepetir.Name = "lblRepetir";
            lblRepetir.Size = new Size(54, 15);
            lblRepetir.TabIndex = 5;
            lblRepetir.Text = "Repetir:";
            // 
            // txtRepetir
            // 
            txtRepetir.Location = new Point(130, 127);
            txtRepetir.MaxLength = 50;
            txtRepetir.Name = "txtRepetir";
            txtRepetir.Size = new Size(200, 23);
            txtRepetir.TabIndex = 6;
            txtRepetir.UseSystemPasswordChar = true;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(130, 170);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(95, 30);
            btnCrear.TabIndex = 7;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += BtnCrear_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(235, 170);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(95, 30);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // FrmAccesoCliente
            // 
            AcceptButton = btnCrear;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(360, 220);
            Controls.Add(btnCancelar);
            Controls.Add(btnCrear);
            Controls.Add(txtRepetir);
            Controls.Add(lblRepetir);
            Controls.Add(txtContrasena);
            Controls.Add(lblContrasena);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblCliente);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAccesoCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Crear acceso para el cliente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Label lblRepetir;
        private TextBox txtRepetir;
        private Button btnCrear;
        private Button btnCancelar;
    }
}
