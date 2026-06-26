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
    public class SensorRpm : ObdSensor
    {
        private readonly ObservableValue _observableValue = new ObservableValue(0);

        public SensorRpm() : base("RPM", "010C", "RPM", minVal: 0, maxVal: 8000, bytes => {
            if (bytes.Length < 2) return 0;
            return (bytes[0] * 256.0 + bytes[1]) / 4.0;
        })
        {
        }

        public override void ActualizarValor(double nuevoValor)
        {
            nuevoValor = Convert.ToDouble(Convert.ToInt32(nuevoValor));
            _observableValue.Value = nuevoValor;
        }

        protected override System.Windows.Forms.Control CrearGraficoVisual()
        {
            var pieChart = new PieChart
            {
                InitialRotation = -225,
                MaxAngle = 270,
                MinValue = ValorMinimoEsperado,
                MaxValue = ValorMaximoEsperado,
                Dock = System.Windows.Forms.DockStyle.Fill
            };

            pieChart.Series = GaugeGenerator.BuildSolidGauge(
                new GaugeItem(_observableValue, series =>
                {
                    series.Fill = new SolidColorPaint(SKColors.YellowGreen);
                    series.DataLabelsSize = 50;
                    series.DataLabelsPaint = new SolidColorPaint(SKColors.Red);
                    series.DataLabelsPosition = PolarLabelsPosition.ChartCenter;
                    series.InnerRadius = 85;
                }),
                new GaugeItem(GaugeItem.Background, series =>
                {
                    series.InnerRadius = 85;
                    series.Fill = new SolidColorPaint(new SKColor(100, 181, 246, 90));
                })
            );

            return pieChart;
        }
    }
}
