using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace pyRegistroAsistencia
{
    public partial class SubFrmAyuda : Form
    {
        public SubFrmAyuda()
        {
            InitializeComponent();
            this.Load += SubFrmAyuda_Load;
            this.Resize += SubFrmAyuda_Resize;
        }

        private void CentrarPanel()
        {
            if (panelAyuda == null) return;

            panelAyuda.Dock = DockStyle.None;
            panelAyuda.Anchor = AnchorStyles.None;
        
            var contenedor = panelAyuda.Parent ?? this;


            int contenedorWidth = (contenedor is Form f) ? f.ClientSize.Width : contenedor.ClientSize.Width;
            int contenedorHeight = (contenedor is Form f2) ? f2.ClientSize.Height : contenedor.ClientSize.Height;


            int nuevaLeft = Math.Max(0, (contenedorWidth - panelAyuda.Width) / 2);
            int offsetY = -50;
            int nuevaTop = (contenedorHeight - panelAyuda.Height) / 2 + offsetY;

            panelAyuda.Left = nuevaLeft;
            panelAyuda.Top = nuevaTop;

            panelAyuda.BringToFront();
        }

        private async void SubFrmAyuda_Load(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                CentrarPanel();
            }));

            string rutaPDF = @"C:\Users\Carolay\OneDrive\Datos adjuntos\Documentos\GitHub\Registro_Asistencia_Camd\bin\Debug\net8.0-windows\pdf\manual.pdf";

            if (!File.Exists(rutaPDF))
            {
                MessageBox.Show("El PDF no existe: " + rutaPDF);
                return;
            }

            try
            {
                await webViewPDF.EnsureCoreWebView2Async(null);
                string fileUri = new Uri(rutaPDF).AbsoluteUri;
                webViewPDF.CoreWebView2.Navigate(fileUri);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error WebView2: " + ex.Message);
            }
        }

        private void SubFrmAyuda_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized) { CentrarPanel(); return; }
        }
    }
}
