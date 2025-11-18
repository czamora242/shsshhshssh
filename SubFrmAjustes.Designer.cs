namespace pyRegistroAsistencia
{
    partial class SubFrmAjustes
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
            openFileDialog1 = new OpenFileDialog();
            panelAjustes = new Panel();
            btnGuardarCambios = new Button();
            picImagenEvento = new PictureBox();
            cmbEventoPrincipal = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            btnSeleccionarImagen = new Button();
            lblRegistroUsuarios = new Label();
            panelAjustes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImagenEvento).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // panelAjustes
            // 
            panelAjustes.Anchor = AnchorStyles.None;
            panelAjustes.Controls.Add(btnGuardarCambios);
            panelAjustes.Controls.Add(picImagenEvento);
            panelAjustes.Controls.Add(cmbEventoPrincipal);
            panelAjustes.Controls.Add(label3);
            panelAjustes.Controls.Add(label1);
            panelAjustes.Controls.Add(btnSeleccionarImagen);
            panelAjustes.Controls.Add(lblRegistroUsuarios);
            panelAjustes.Location = new Point(188, 46);
            panelAjustes.Name = "panelAjustes";
            panelAjustes.Size = new Size(631, 519);
            panelAjustes.TabIndex = 75;
            // 
            // btnGuardarCambios
            // 
            btnGuardarCambios.BackColor = Color.FromArgb(9, 15, 70);
            btnGuardarCambios.ForeColor = SystemColors.HighlightText;
            btnGuardarCambios.Location = new Point(336, 143);
            btnGuardarCambios.Name = "btnGuardarCambios";
            btnGuardarCambios.Size = new Size(204, 29);
            btnGuardarCambios.TabIndex = 81;
            btnGuardarCambios.Text = "GUARDAR CAMBIOS";
            btnGuardarCambios.UseVisualStyleBackColor = false;
            // 
            // picImagenEvento
            // 
            picImagenEvento.Location = new Point(83, 247);
            picImagenEvento.Name = "picImagenEvento";
            picImagenEvento.Size = new Size(465, 256);
            picImagenEvento.TabIndex = 80;
            picImagenEvento.TabStop = false;
            // 
            // cmbEventoPrincipal
            // 
            cmbEventoPrincipal.FormattingEnabled = true;
            cmbEventoPrincipal.Location = new Point(229, 81);
            cmbEventoPrincipal.Name = "cmbEventoPrincipal";
            cmbEventoPrincipal.Size = new Size(250, 28);
            cmbEventoPrincipal.TabIndex = 79;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(105, 84);
            label3.Name = "label3";
            label3.Size = new Size(118, 20);
            label3.TabIndex = 78;
            label3.Text = "Evento Principal:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(271, 209);
            label1.Name = "label1";
            label1.Size = new Size(79, 22);
            label1.TabIndex = 77;
            label1.Text = "IMAGEN";
            // 
            // btnSeleccionarImagen
            // 
            btnSeleccionarImagen.BackColor = Color.FromArgb(9, 15, 70);
            btnSeleccionarImagen.ForeColor = SystemColors.HighlightText;
            btnSeleccionarImagen.Location = new Point(105, 143);
            btnSeleccionarImagen.Name = "btnSeleccionarImagen";
            btnSeleccionarImagen.Size = new Size(204, 29);
            btnSeleccionarImagen.TabIndex = 76;
            btnSeleccionarImagen.Text = "CAMBIAR IMAGEN";
            btnSeleccionarImagen.UseVisualStyleBackColor = false;
            // 
            // lblRegistroUsuarios
            // 
            lblRegistroUsuarios.AutoSize = true;
            lblRegistroUsuarios.Font = new Font("Trebuchet MS", 10.8F, FontStyle.Bold);
            lblRegistroUsuarios.ForeColor = Color.FromArgb(9, 15, 70);
            lblRegistroUsuarios.Location = new Point(218, 16);
            lblRegistroUsuarios.Name = "lblRegistroUsuarios";
            lblRegistroUsuarios.Size = new Size(191, 23);
            lblRegistroUsuarios.TabIndex = 75;
            lblRegistroUsuarios.Text = "AJUSTES DEL SISTEMA";
            // 
            // SubFrmAjustes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 553);
            Controls.Add(panelAjustes);
            Name = "SubFrmAjustes";
            Text = "SubFrmAjustes";
            Load += SubFrmAjustes_Load;
            panelAjustes.ResumeLayout(false);
            panelAjustes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picImagenEvento).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLimpiar;
        private Button btnAgregar;
        private Label label6;
        private DateTimePicker dtpFin;
        private Label label5;
        private DateTimePicker dtpInicio;
        private Label label4;
        private TextBox txtLugar;
        private Button btnEliminar;
        private Label lblRol;
        private Label lblContraseña;
        private Label lblUsuario;
        private TextBox txtTipoEvento;
        private ComboBox cmbFacultad;
        private TextBox txtDescripcion;
        private OpenFileDialog openFileDialog1;
        private Panel panelAjustes;
        private Button btnGuardarCambios;
        private PictureBox picImagenEvento;
        private ComboBox cmbEventoPrincipal;
        private Label label3;
        private Label label1;
        private Button btnSeleccionarImagen;
        private Label lblRegistroUsuarios;
    }
}