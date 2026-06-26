using System;
using System.Windows.Forms;

namespace CarStudio
{
    public class frmAnalisisIA : Form
    {
        private readonly RichTextBox rtbReporte;
        private readonly Button btnCopiar;
        private readonly Button btnCerrar;

        public frmAnalisisIA(string titulo, string reporte)
        {
            this.Text = titulo;
            this.Size = new System.Drawing.Size(750, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimizeBox = false;
            this.ShowIcon = false;

            // Panel inferior para botones
            var panelBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Padding = new Padding(10),
                BackColor = System.Drawing.Color.FromArgb(240, 244, 248)
            };

            btnCerrar = new Button
            {
                Text = "Cerrar",
                DialogResult = DialogResult.Cancel,
                Dock = DockStyle.Right,
                Width = 100,
                UseVisualStyleBackColor = true
            };
            btnCerrar.Click += (s, e) => this.Close();

            btnCopiar = new Button
            {
                Text = "Copiar al Portapapeles",
                Dock = DockStyle.Left,
                Width = 180,
                UseVisualStyleBackColor = true
            };
            btnCopiar.Click += (s, e) =>
            {
                if (!string.IsNullOrEmpty(rtbReporte.Text))
                {
                    Clipboard.SetText(rtbReporte.Text);
                    MessageBox.Show("Reporte copiado al portapapeles con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            panelBotones.Controls.Add(btnCopiar);
            panelBotones.Controls.Add(btnCerrar);

            // RichTextBox para el reporte
            rtbReporte = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = System.Drawing.Color.White,
                ForeColor = System.Drawing.Color.FromArgb(45, 55, 72),
                Font = new System.Drawing.Font("Segoe UI", 11F),
                Padding = new Padding(15),
                Text = reporte
            };

            this.Controls.Add(rtbReporte);
            this.Controls.Add(panelBotones);
        }
    }
}
