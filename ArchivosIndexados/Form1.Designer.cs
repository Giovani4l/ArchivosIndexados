namespace ArchivosIndexados
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblId = new Label();
            txtId = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDatos = new Label();
            txtDatos = new TextBox();
            btnAgregar = new Button();
            btnBuscar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnGuardar = new Button();
            lstRegistros = new ListBox();
            lblRegistros = new Label();
            contextMenuGuardar = new ContextMenuStrip(components);
            menuTxt = new ToolStripMenuItem();
            menuCsv = new ToolStripMenuItem();
            menuXml = new ToolStripMenuItem();
            menuJson = new ToolStripMenuItem();
            contextMenuGuardar.SuspendLayout();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(18, 15);
            lblId.Name = "lblId";
            lblId.Size = new Size(21, 15);
            lblId.TabIndex = 0;
            lblId.Text = "ID:";
            // 
            // txtId
            // 
            txtId.Location = new Point(88, 13);
            txtId.Margin = new Padding(3, 2, 3, 2);
            txtId.Name = "txtId";
            txtId.Size = new Size(176, 23);
            txtId.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(18, 45);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(88, 43);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(176, 23);
            txtNombre.TabIndex = 3;
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Location = new Point(18, 75);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(40, 15);
            lblDatos.TabIndex = 4;
            lblDatos.Text = "Datos:";
            // 
            // txtDatos
            // 
            txtDatos.Location = new Point(88, 73);
            txtDatos.Margin = new Padding(3, 2, 3, 2);
            txtDatos.Multiline = true;
            txtDatos.Name = "txtDatos";
            txtDatos.Size = new Size(176, 46);
            txtDatos.TabIndex = 5;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(18, 135);
            btnAgregar.Margin = new Padding(3, 2, 3, 2);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(79, 26);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(105, 135);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(79, 26);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(192, 135);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(79, 26);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(105, 172);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(79, 26);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(18, 172);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(79, 26);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lstRegistros
            // 
            lstRegistros.FormattingEnabled = true;
            lstRegistros.Location = new Point(298, 30);
            lstRegistros.Margin = new Padding(3, 2, 3, 2);
            lstRegistros.Name = "lstRegistros";
            lstRegistros.Size = new Size(377, 274);
            lstRegistros.TabIndex = 9;
            // 
            // lblRegistros
            // 
            lblRegistros.AutoSize = true;
            lblRegistros.Location = new Point(298, 13);
            lblRegistros.Name = "lblRegistros";
            lblRegistros.Size = new Size(58, 15);
            lblRegistros.TabIndex = 10;
            lblRegistros.Text = "Registros:";
            // 
            // contextMenuGuardar
            // 
            contextMenuGuardar.Items.AddRange(new ToolStripItem[] { menuTxt, menuCsv, menuXml, menuJson });
            contextMenuGuardar.Name = "contextMenuGuardar";
            contextMenuGuardar.Size = new Size(181, 114);
            // 

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btnGuardar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblRegistros);
            Controls.Add(lstRegistros);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(btnAgregar);
            Controls.Add(txtDatos);
            Controls.Add(lblDatos);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Gestión de Archivos Indexados";
            contextMenuGuardar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private TextBox txtId;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDatos;
        private TextBox txtDatos;
        private Button btnAgregar;
        private Button btnBuscar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnGuardar;
        private ListBox lstRegistros;
        private Label lblRegistros;
        private ContextMenuStrip contextMenuGuardar;
        private ToolStripMenuItem menuTxt;
        private ToolStripMenuItem menuCsv;
        private ToolStripMenuItem menuXml;
        private ToolStripMenuItem menuJson;
    }
}
