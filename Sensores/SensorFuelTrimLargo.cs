using System;
using System.Windows.Forms;
using LiveChartsCore.Defaults;

namespace CarStudio.Sensores
{
    public class SensorFuelTrimLargo : ObdSensor
    {
        private readonly ObservableValue _observableValue = new ObservableValue(0);
        private Label? _labelVisual;

        public SensorFuelTrimLargo()
            : base("Ajuste Comb. Largo (LTFT)", "0107", "%", minVal: -100, maxVal: 100, bytes => {
                if (bytes.Length < 1) return 0;
                return (bytes[0] - 128.0) * 100.0 / 128.0;
            })
        {
        }

        public override void ActualizarValor(double nuevoValor)
        {
            _observableValue.Value = nuevoValor;

            if (_labelVisual != null && !_labelVisual.IsDisposed)
            {
                _labelVisual.Invoke(new Action(() =>
                {
                    string signo = nuevoValor >= 0 ? "+" : "";
                    _labelVisual.Text = $"{signo}{Math.Round(nuevoValor, 2)} {Unidad}";
                }));
            }
        }

        protected override Control CrearGraficoVisual()
        {
            _labelVisual = new Label
            {
                Text = $"0.0 {Unidad}",
                Font = new System.Drawing.Font("Segoe UI", 32, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.MediumSeaGreen,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            return _labelVisual;
        }
    }
}
