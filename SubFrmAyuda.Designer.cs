namespace pyRegistroAsistencia
{
    partial class SubFrmAyuda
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
            panelAyuda = new Panel();
            label3 = new Label();
            label2 = new Label();
            webViewPDF = new Microsoft.Web.WebView2.WinForms.WebView2();
            label1 = new Label();
            panelAyuda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewPDF).BeginInit();
            SuspendLayout();
            // 
            // panelAyuda
            // 
            panelAyuda.AutoScroll = true;
            panelAyuda.AutoSize = true;
            panelAyuda.BackColor = Color.FromArgb(225, 225, 225);
            panelAyuda.Controls.Add(label3);
            panelAyuda.Controls.Add(label2);
            panelAyuda.Controls.Add(webViewPDF);
            panelAyuda.Controls.Add(label1);
            panelAyuda.Location = new Point(2, 6);
            panelAyuda.Name = "panelAyuda";
            panelAyuda.Size = new Size(1027, 645);
            panelAyuda.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(126, 49);
            label3.Name = "label3";
            label3.Size = new Size(741, 23);
            label3.TabIndex = 4;
            label3.Text = "Trujillo Buendia, Max || Zamora Ruiz, Carolay || Ruda Peña, Ariadna || Romero Calderon, Danika";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(441, 9);
            label2.Name = "label2";
            label2.Size = new Size(136, 25);
            label2.TabIndex = 3;
            label2.Text = "INTEGRANTES";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // webViewPDF
            // 
            webViewPDF.AllowExternalDrop = true;
            webViewPDF.CreationProperties = null;
            webViewPDF.DefaultBackgroundColor = Color.White;
            webViewPDF.Location = new Point(8, 115);
            webViewPDF.Name = "webViewPDF";
            webViewPDF.Size = new Size(1010, 527);
            webViewPDF.TabIndex = 2;
            webViewPDF.ZoomFactor = 1D;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(431, 86);
            label1.Name = "label1";
            label1.Size = new Size(161, 25);
            label1.TabIndex = 1;
            label1.Text = "MANUAL DE USO";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // SubFrmAyuda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(225, 225, 225);
            ClientSize = new Size(1032, 553);
            Controls.Add(panelAyuda);
            Name = "SubFrmAyuda";
            Text = "SubFrmAyuda";
            panelAyuda.ResumeLayout(false);
            panelAyuda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)webViewPDF).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelAyuda;
        private Label label3;
        private Label label2;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewPDF;
        private Label label1;
    }
}