using LiveChartsCore.Defaults;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView.Extensions;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;
using System;

namespace CarStudio.Sensores
{
    public class SensorTempCatalizador : ObdSensor
    {
        private readonly ObservableValue _observableValue = new ObservableValue(0);

        public SensorTempCatalizador()
            : base("Temp. Catalizador", "013C", "°C", minVal: -40, maxVal: 1000, bytes => {
                if (bytes.Length < 2) return 0;
                return (bytes[0] * 256.0 + bytes[1]) / 10.0 - 40.0;
            })
        {
        }

        public override void ActualizarValor(double nuevoValor)
        {
            _observableValue.Value = nuevoValor;
        }

        protected override System.Windows.Forms.Control CrearGraficoVisual()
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
                    series =>
                    {
                        series.DataLabelsSize = 50;
                        series.DataLabelsPaint = new SolidColorPaint(SKColors.OrangeRed);
                        series.DataLabelsPosition = PolarLabelsPosition.ChartCenter;
                        series.MaxRadialColumnWidth = 50;
                    })
                );

            return pieChart;
        }
    }
}
