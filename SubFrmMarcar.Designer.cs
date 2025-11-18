namespace pyRegistroAsistencia
{
    partial class SubFrmMarcar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtDni = new TextBox();
            btnMarcar = new Button();
            dgvAsistencias = new DataGridView();
            dgvRegistradas = new DataGridView();
            lblResultado = new Label();
            btnEliminar = new Button();
            cmbFiltro = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRegistradas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 10.8F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(9, 15, 70);
            label1.Location = new Point(23, 17);
            label1.Name = "label1";
            label1.Size = new Size(204, 23);
            label1.TabIndex = 0;
            label1.Text = "Marcar Asistencia (DNI)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.FromArgb(9, 15, 70);
            label2.Location = new Point(23, 65);
            label2.Name = "label2";
            label2.Size = new Size(141, 20);
            label2.TabIndex = 1;
            label2.Text = "Ingrese su DNI aquí:";
            // 
            // txtDni
            // 
            txtDni.Location = new Point(160, 60);
            txtDni.Margin = new Padding(3, 4, 3, 4);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(205, 27);
            txtDni.TabIndex = 2;
            // 
            // btnMarcar
            // 
            btnMarcar.BackColor = Color.FromArgb(9, 15, 70);
            btnMarcar.FlatAppearance.BorderColor = Color.Silver;
            btnMarcar.FlatAppearance.MouseOverBackColor = Color.FromArgb(156, 156, 156);
            btnMarcar.FlatStyle = FlatStyle.Flat;
            btnMarcar.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold);
            btnMarcar.ForeColor = Color.FromArgb(225, 225, 225);
            btnMarcar.Location = new Point(390, 53);
            btnMarcar.Margin = new Padding(3, 4, 3, 4);
            btnMarcar.Name = "btnMarcar";
            btnMarcar.Size = new Size(178, 43);
            btnMarcar.TabIndex = 3;
            btnMarcar.Text = "Marcar Asistencia";
            btnMarcar.UseVisualStyleBackColor = false;
            btnMarcar.Click += btnMarcar_Click;
            // 
            // dgvAsistencias
            // 
            dgvAsistencias.AllowUserToAddRows = false;
            dgvAsistencias.AllowUserToDeleteRows = false;
            dgvAsistencias.Anchor = AnchorStyles.None;
            dgvAsistencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAsistencias.BackgroundColor = Color.FromArgb(65, 92, 149);
            dgvAsistencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistencias.Location = new Point(23, 110);
            dgvAsistencias.Margin = new Padding(3, 4, 3, 4);
            dgvAsistencias.Name = "dgvAsistencias";
            dgvAsistencias.ReadOnly = true;
            dgvAsistencias.RowHeadersVisible = false;
            dgvAsistencias.RowHeadersWidth = 51;
            dgvAsistencias.Size = new Size(934, 226);
            dgvAsistencias.TabIndex = 4;
            // 
            // dgvRegistradas
            // 
            dgvRegistradas.AllowUserToAddRows = false;
            dgvRegistradas.AllowUserToDeleteRows = false;
            dgvRegistradas.Anchor = AnchorStyles.None;
            dgvRegistradas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistradas.BackgroundColor = Color.FromArgb(65, 149, 92);
            dgvRegistradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRegistradas.Location = new Point(23, 344);
            dgvRegistradas.Margin = new Padding(3, 4, 3, 4);
            dgvRegistradas.Name = "dgvRegistradas";
            dgvRegistradas.ReadOnly = true;
            dgvRegistradas.RowHeadersVisible = false;
            dgvRegistradas.RowHeadersWidth = 51;
            dgvRegistradas.Size = new Size(934, 204);
            dgvRegistradas.TabIndex = 5;
            // 
            // lblResultado
            // 
            lblResultado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultado.Location = new Point(23, 113);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(686, 40);
            lblResultado.TabIndex = 6;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.DarkRed;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(594, 53);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(137, 43);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar Asistencia";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // cmbFiltro
            // 
            cmbFiltro.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltro.Items.AddRange(new object[] { "Asistió", "No asistió", "Todos" });
            cmbFiltro.Location = new Point(754, 61);
            cmbFiltro.Margin = new Padding(3, 4, 3, 4);
            cmbFiltro.Name = "cmbFiltro";
            cmbFiltro.Size = new Size(0, 28);
            cmbFiltro.TabIndex = 0;
            cmbFiltro.SelectedIndexChanged += cmbFiltro_SelectedIndexChanged;
            // 
            // SubFrmMarcar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(225, 225, 225);
            ClientSize = new Size(1032, 553);
            Controls.Add(cmbFiltro);
            Controls.Add(btnEliminar);
            Controls.Add(dgvRegistradas);
            Controls.Add(dgvAsistencias);
            Controls.Add(lblResultado);
            Controls.Add(btnMarcar);
            Controls.Add(txtDni);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SubFrmMarcar";
            Text = "Marcar Asistencia";
            Load += SubFrmMarcar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAsistencias).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRegistradas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtDni;
        private Button btnMarcar;
        private DataGridView dgvAsistencias;
        private DataGridView dgvRegistradas;
        private Label lblResultado;
        private Button btnEliminar;
        private ComboBox cmbFiltro;
    }
}
