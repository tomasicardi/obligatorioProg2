namespace Obligatorio_Presentacion
{
    partial class FrmCatalogos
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
            lblCatalogo = new Label();
            cboCatalogo = new ComboBox();
            dgvItems = new DataGridView();
            grpDatos = new GroupBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            btnGuardar = new Button();
            btnNuevo = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            grpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // lblCatalogo
            // 
            lblCatalogo.AutoSize = true;
            lblCatalogo.Location = new Point(12, 15);
            lblCatalogo.Name = "lblCatalogo";
            lblCatalogo.Size = new Size(60, 15);
            lblCatalogo.TabIndex = 0;
            lblCatalogo.Text = "Catálogo:";
            // 
            // cboCatalogo
            // 
            cboCatalogo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCatalogo.Location = new Point(80, 12);
            cboCatalogo.Name = "cboCatalogo";
            cboCatalogo.Size = new Size(250, 23);
            cboCatalogo.TabIndex = 1;
            cboCatalogo.SelectedIndexChanged += CboCatalogo_SelectedIndexChanged;
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(12, 45);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(330, 343);
            dgvItems.TabIndex = 2;
            dgvItems.CellClick += DgvItems_CellClick;
            // 
            // grpDatos
            // 
            grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnNuevo);
            grpDatos.Location = new Point(355, 45);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(253, 140);
            grpDatos.TabIndex = 3;
            grpDatos.TabStop = false;
            grpDatos.Text = "Nuevo";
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
            txtNombre.Size = new Size(222, 23);
            txtNombre.TabIndex = 1;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(15, 90);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(105, 30);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(132, 90);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(105, 30);
            btnNuevo.TabIndex = 3;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += BtnNuevo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEliminar.Location = new Point(355, 195);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(253, 30);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar el seleccionado";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // FrmCatalogos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 400);
            Controls.Add(btnEliminar);
            Controls.Add(grpDatos);
            Controls.Add(dgvItems);
            Controls.Add(cboCatalogo);
            Controls.Add(lblCatalogo);
            Name = "FrmCatalogos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Catálogos";
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCatalogo;
        private ComboBox cboCatalogo;
        private DataGridView dgvItems;
        private GroupBox grpDatos;
        private Label lblNombre;
        private TextBox txtNombre;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnEliminar;
    }
}
