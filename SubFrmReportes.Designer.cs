namespace pyRegistroAsistencia
{
    partial class SubFrmReportes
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
            cboEventos = new ComboBox();
            btnBuscar = new Button();
            dgvReporte = new DataGridView();
            btnExcel = new Button();
            btnPDF = new Button();
            btnImprimir = new Button();
            label2 = new Label();
            label1 = new Label();
            panelReporte = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            panelReporte.SuspendLayout();
            SuspendLayout();
            // 
            // cboEventos
            // 
            cboEventos.Location = new Point(261, 103);
            cboEventos.Name = "cboEventos";
            cboEventos.Size = new Size(300, 28);
            cboEventos.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.MidnightBlue;
            btnBuscar.ForeColor = SystemColors.ButtonHighlight;
            btnBuscar.Location = new Point(582, 98);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(112, 40);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.BackgroundColor = Color.White;
            dgvReporte.ColumnHeadersHeight = 29;
            dgvReporte.Location = new Point(101, 158);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersWidth = 51;
            dgvReporte.Size = new Size(760, 260);
            dgvReporte.TabIndex = 4;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(101, 438);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(120, 35);
            btnExcel.TabIndex = 5;
            btnExcel.Text = "Exportar Excel";
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPDF
            // 
            btnPDF.Location = new Point(241, 438);
            btnPDF.Name = "btnPDF";
            btnPDF.Size = new Size(120, 35);
            btnPDF.TabIndex = 6;
            btnPDF.Text = "Exportar PDF";
            btnPDF.Click += btnPDF_Click;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(381, 438);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(120, 35);
            btnImprimir.TabIndex = 7;
            btnImprimir.Text = "Imprimir";
            btnImprimir.Click += btnImprimir_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(101, 108);
            label2.Name = "label2";
            label2.Size = new Size(152, 20);
            label2.TabIndex = 1;
            label2.Text = "Seleccione un evento:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(423, 32);
            label1.Name = "label1";
            label1.Size = new Size(111, 28);
            label1.TabIndex = 8;
            label1.Text = "REPORTES";
            // 
            // panelReporte
            // 
            panelReporte.AutoScroll = true;
            panelReporte.Controls.Add(label1);
            panelReporte.Controls.Add(label2);
            panelReporte.Controls.Add(cboEventos);
            panelReporte.Controls.Add(btnBuscar);
            panelReporte.Controls.Add(dgvReporte);
            panelReporte.Controls.Add(btnExcel);
            panelReporte.Controls.Add(btnPDF);
            panelReporte.Controls.Add(btnImprimir);
            panelReporte.Location = new Point(45, 27);
            panelReporte.Name = "panelReporte";
            panelReporte.Size = new Size(948, 494);
            panelReporte.TabIndex = 9;
            // 
            // SubFrmReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(225, 225, 225);
            ClientSize = new Size(1032, 553);
            Controls.Add(panelReporte);
            Name = "SubFrmReportes";
            Text = "SubFrmReportes";
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            panelReporte.ResumeLayout(false);
            panelReporte.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label2;
        private ComboBox cboEventos;
        private Button btnBuscar;
        private DataGridView dgvReporte;
        private Button btnExcel;
        private Button btnPDF;
        private Button btnImprimir;
        private Label label1;
        private Panel panelReporte;
    }
}
