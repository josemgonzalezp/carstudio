using LiveChartsCore.Defaults;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView.Extensions;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStudio.Sensores
{
    public class SensorTemperatura : ObdSensor
    {
        private readonly ObservableValue _observableValue = new ObservableValue(0);
        private ProgressBar _progressVisual;

        public SensorTemperatura()
            : base("Temperatura", "0105", "°C", minVal: -40, maxVal: 215, bytes => {
                if (bytes.Length < 1) return 0;
                return Convert.ToInt32(bytes[0] - 40);
            })
        {

        }

        public override void ActualizarValor(double nuevoValor)
        {
            nuevoValor = Convert.ToDouble(Convert.ToInt32(nuevoValor));
            _observableValue.Value = nuevoValor;
        }

        protected override Control CrearGraficoVisual()
        {
            var pieChart = new PieChart
            {
                InitialRotation = -90,
                MinValue = ValorMinimoEsperado,
                MaxValue = ValorMaximoEsperado,
                Dock = System.Windows.Forms.DockStyle.Fill
            };

            pieChart.Series = GaugeGenerator.BuildSolidGauge(
                new GaugeItem(
                    _observableValue,
                    series =>    // the series style
                    {
                        series.DataLabelsSize = 50;
                        series.DataLabelsPaint = new SolidColorPaint(SKColors.Red);
                        series.DataLabelsPosition = PolarLabelsPosition.ChartCenter;
                        series.MaxRadialColumnWidth = 50;
                        series.DataLabelsSize = 50;
                    })
                );

            return pieChart;
        }
    }
}
