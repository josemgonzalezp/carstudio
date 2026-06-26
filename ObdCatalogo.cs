using CarStudio.Sensores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStudio
{
    public static class ObdCatalogo
    {
        public static List<ObdSensor> ObtenerSensoresConfigurados()
        {
            return new List<ObdSensor>
            {
                new SensorRpm(),
                new SensorVelocidad(),
                new SensorTemperatura(),
                new SensorOxigeno(1),
                new SensorOxigeno(2),
                new SensorTempCatalizador(),
                new SensorFuelTrimCorto(),
                new SensorFuelTrimLargo()
            };
        }
    }
}
