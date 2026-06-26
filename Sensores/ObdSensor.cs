using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CarStudio.Sensores
{
    public abstract class ObdSensor
    {
        public string Nombre { get; private set; }
        public string Comando { get; private set; }
        public string Unidad { get; private set; }
        public string CabeceraEsperada { get; private set; }
        public double ValorMinimoEsperado { get; private set; }
        public double ValorMaximoEsperado { get; private set; }

        private readonly Func<byte[], double> _formulaConversion;

        protected ObdSensor(string nombre, string comando, string unidad, double minVal, double maxVal, Func<byte[], double> formulaConversion)
        {
            Nombre = nombre;
            Comando = comando + "\r";
            Unidad = unidad;
            ValorMinimoEsperado = minVal;
            ValorMaximoEsperado = maxVal;
            _formulaConversion = formulaConversion;

            string comandoLimpio = comando.Replace(" ", "").Trim();
            CabeceraEsperada = "4" + comandoLimpio.Substring(1);
        }

        public double EjecutarFormula(byte[] bytes)
        {
            double resultado = _formulaConversion(bytes);

            // Filtro de ruido o lectura anómala en la misma base
            if (resultado < ValorMinimoEsperado || resultado > ValorMaximoEsperado)
            {
                throw new ArgumentOutOfRangeException($"El valor {resultado} {Unidad} está fuera de los límites esperados para {Nombre}.");
            }

            return resultado;
        }

        protected abstract System.Windows.Forms.Control CrearGraficoVisual();

        public System.Windows.Forms.Control CrearMedidorVisual()
        {
            var cardPanel = new System.Windows.Forms.TableLayoutPanel
            {
                RowCount = 2,
                ColumnCount = 1,
                Dock = System.Windows.Forms.DockStyle.Fill,
                Padding = new System.Windows.Forms.Padding(8),
                Margin = new System.Windows.Forms.Padding(8),
                BackColor = System.Drawing.Color.White
            };

            cardPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            cardPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            cardPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));

            var lblTitulo = new System.Windows.Forms.Label
            {
                Text = Nombre.ToUpper(),
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(70, 80, 95),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Dock = System.Windows.Forms.DockStyle.Fill
            };

            System.Windows.Forms.Control grafico = CrearGraficoVisual();
            grafico.Dock = System.Windows.Forms.DockStyle.Fill;

            cardPanel.Controls.Add(lblTitulo, 0, 0);
            cardPanel.Controls.Add(grafico, 0, 1);

            return cardPanel;
        }

        public abstract void ActualizarValor(double nuevoValor);
    }
}
