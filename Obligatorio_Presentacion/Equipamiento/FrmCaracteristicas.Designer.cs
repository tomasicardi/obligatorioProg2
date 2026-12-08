namespace Obligatorio_Presentacion
{
    partial class FrmCaracteristicas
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
            dgvCaracteristicas = new DataGridView();
            grpDatos = new GroupBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblUnidad = new Label();
            txtUnidad = new TextBox();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCaracteristicas).BeginInit();
            grpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCaracteristicas
            // 
            dgvCaracteristicas.AllowUserToAddRows = false;
            dgvCaracteristicas.AllowUserToDeleteRows = false;
            dgvCaracteristicas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCaracteristicas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCaracteristicas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCaracteristicas.Location = new Point(12, 12);
            dgvCaracteristicas.MultiSelect = false;
            dgvCaracteristicas.Name = "dgvCaracteristicas";
            dgvCaracteristicas.ReadOnly = true;
            dgvCaracteristicas.RowHeadersVisible = false;
            dgvCaracteristicas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCaracteristicas.Size = new Size(330, 356);
            dgvCaracteristicas.TabIndex = 0;
            dgvCaracteristicas.CellClick += DgvCaracteristicas_CellClick;
            // 
            // grpDatos
            // 
            grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(lblUnidad);
            grpDatos.Controls.Add(txtUnidad);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnNuevo);
            grpDatos.Location = new Point(355, 12);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(233, 185);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Nueva característica";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(15, 28);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(48, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(15, 46);
            txtNombre.MaxLength = 30;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(202, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblUnidad
            // 
            lblUnidad.AutoSize = true;
            lblUnidad.Location = new Point(15, 80);
            lblUnidad.Name = "lblUnidad";
            lblUnidad.Size = new Size(180, 15);
            lblUnidad.TabIndex = 2;
            lblUnidad.Text = "Unidad de medida (opcional):";
            // 
            // txtUnidad
            // 
            txtUnidad.Location = new Point(15, 98);
            txtUnidad.MaxLength = 15;
            txtUnidad.Name = "txtUnidad";
            txtUnidad.Size = new Size(202, 23);
            txtUnidad.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(15, 138);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(95, 30);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(122, 138);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(95, 30);
            btnNuevo.TabIndex = 5;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += BtnNuevo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEliminar.Location = new Point(355, 210);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(233, 30);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar la seleccionada";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // FrmCaracteristicas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 380);
            Controls.Add(btnEliminar);
            Controls.Add(grpDatos);
            Controls.Add(dgvCaracteristicas);
            Name = "FrmCaracteristicas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Características";
            ((System.ComponentModel.ISupportInitialize)dgvCaracteristicas).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCaracteristicas;
        private GroupBox grpDatos;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblUnidad;
        private TextBox txtUnidad;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
    }
}
