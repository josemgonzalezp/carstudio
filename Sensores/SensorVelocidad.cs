using LiveChartsCore.Defaults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStudio.Sensores
{
    public class SensorVelocidad : ObdSensor
    {
        private readonly ObservableValue _observableValue = new ObservableValue(0);
        private Label _labelVisual;

        public SensorVelocidad()
            : base("Velocidad", "010D", "km/h", minVal: 0, maxVal: 250, bytes => {
                // Fórmula para velocidad (es simplemente el primer byte)
                if (bytes.Length < 1) return 0;
                return bytes[0];
            })
        {

        }

        public override void ActualizarValor(double nuevoValor)
        {
            nuevoValor = Convert.ToDouble(Convert.ToInt32(nuevoValor));
            _observableValue.Value = nuevoValor;

            // Cada vez que el valor cambia, actualizamos el texto del Label en tiempo real
            if (_labelVisual != null && !_labelVisual.IsDisposed)
            {
                // Como esto viene del hilo del puerto serie (hilo secundario), 
                // invocamos de forma segura al hilo principal para tocar el control visual
                _labelVisual.Invoke(new Action(() =>
                {
                    _labelVisual.Text = $"{Math.Round(nuevoValor, 0)} {Unidad}";
                }));
            }
        }

        protected override Control CrearGraficoVisual()
        {
            // Creamos un Label nativo y lo configuramos a nuestro gusto
            _labelVisual = new Label
            {
                Text = $"0 {Unidad}",
                Font = new System.Drawing.Font("Segoe UI", 32, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.Red,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            return _labelVisual;
        }
    }
}
