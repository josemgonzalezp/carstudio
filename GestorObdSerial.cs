using CarStudio.Sensores;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace CarStudio
{
    public class DatosObdRecibidosEventArgs : EventArgs
    {
        public ObdSensor Sensor { get; set; }
        public double Valor { get; set; }

        public DatosObdRecibidosEventArgs(ObdSensor sensor, double valor)
        {
            Sensor = sensor;
            Valor = valor;
        }
    }

    public class GestorObdSerial
    {
        private SerialPort? _elmPort;
        private readonly List<ObdSensor> _sensores;
        private int _sensorActualIndex = 0;
        private string _bufferEntrada = string.Empty;
        private readonly object _bufferLock = new object();
        private readonly object _stateLock = new object();

        // Temporizador Watchdog para evitar bloqueos si no hay respuesta de un comando
        private readonly System.Threading.Timer _watchdogTimer;
        private readonly int _timeoutMs = 2000; // 2 segundos

        // Eventos
        public event EventHandler<DatosObdRecibidosEventArgs>? SensorActualizado;
        public event EventHandler<string>? ErrorOcurrido;
        public event EventHandler? CicloCompletado;

        public GestorObdSerial(List<ObdSensor> sensores)
        {
            _sensores = sensores;
            _watchdogTimer = new System.Threading.Timer(WatchdogCallback, null, Timeout.Infinite, Timeout.Infinite);
        }

        public void Conectar(string puerto, int baudrate)
        {
            lock (_stateLock)
            {
                Desconectar();

                _elmPort = new SerialPort
                {
                    PortName = puerto,
                    BaudRate = baudrate
                };
                _elmPort.DataReceived += Puerto_DataReceived;
                _elmPort.Open();

                // Inicialización básica del ELM327
                EnviarComando("AT Z");
                Thread.Sleep(500);
                EnviarComando("AT E0");
                Thread.Sleep(500);
                EnviarComando("AT SP 0");
                Thread.Sleep(500);

                _sensorActualIndex = 0;
                PedirSiguienteSensor();
            }
        }

        public void Desconectar()
        {
            lock (_stateLock)
            {
                _watchdogTimer.Change(Timeout.Infinite, Timeout.Infinite);

                if (_elmPort != null)
                {
                    _elmPort.DataReceived -= Puerto_DataReceived;
                    if (_elmPort.IsOpen)
                    {
                        try
                        {
                            _elmPort.Close();
                        }
                        catch (Exception)
                        {
                            // Ignorar errores al cerrar
                        }
                    }
                    _elmPort.Dispose();
                    _elmPort = null;
                }

                lock (_bufferLock)
                {
                    _bufferEntrada = string.Empty;
                }
            }
        }

        private void EnviarComando(string comando)
        {
            if (_elmPort != null && _elmPort.IsOpen)
            {
                try
                {
                    _elmPort.Write(comando + "\r");
                }
                catch (Exception ex)
                {
                    ErrorOcurrido?.Invoke(this, $"Error al escribir comando '{comando}': {ex.Message}");
                }
            }
        }

        public void PedirSiguienteSensor()
        {
            if (_sensores == null || _sensores.Count == 0) return;
            
            // Reiniciar watchdog
            _watchdogTimer.Change(_timeoutMs, Timeout.Infinite);

            ObdSensor sensor = _sensores[_sensorActualIndex];
            EnviarComando(sensor.Comando);
        }

        private void Puerto_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (_elmPort == null || !_elmPort.IsOpen) return;

                lock (_bufferLock)
                {
                    _bufferEntrada += _elmPort.ReadExisting();
                }

                if (_bufferEntrada.Contains(">"))
                {
                    string tramaCompleta;
                    lock (_bufferLock)
                    {
                        tramaCompleta = _bufferEntrada;
                        _bufferEntrada = string.Empty;
                    }

                    // Detener el watchdog mientras procesamos la trama y generamos la siguiente petición
                    _watchdogTimer.Change(Timeout.Infinite, Timeout.Infinite);
                    ProcesarTramaYGenerarSiguientePeticion(tramaCompleta);
                }
            }
            catch (Exception ex)
            {
                ErrorOcurrido?.Invoke(this, $"Error en lectura serial: {ex.Message}");
            }
        }

        private void ProcesarTramaYGenerarSiguientePeticion(string trama)
        {
            ObdSensor? sensorDetectado = null;
            double valorReal = 0;
            bool exito = false;
            string? errorMsg = null;

            // Limpiamos caracteres raros, espacios y el indicador '>'
            string tramaLimpia = trama.Replace(" ", "").Replace(">", "").Replace("\r", "").Replace("\n", "").Trim();
            
            if (!tramaLimpia.StartsWith("4"))
            {
                // Si es basura o eco, avanzamos de todos modos para no bloquear
                lock (_stateLock)
                {
                    AvanzarIndiceSensor();
                    PedirSiguienteSensor();
                }
                return;
            }

            sensorDetectado = _sensores.Find(s => tramaLimpia.Contains(s.CabeceraEsperada));

            if (sensorDetectado != null)
            {
                try
                {
                    int inicioDatos = tramaLimpia.IndexOf(sensorDetectado.CabeceraEsperada) + sensorDetectado.CabeceraEsperada.Length;
                    string datosHex = tramaLimpia.Substring(inicioDatos);
                    byte[] bytes = StringToByteArray(datosHex);

                    valorReal = sensorDetectado.EjecutarFormula(bytes);
                    exito = true;
                }
                catch (Exception ex)
                {
                    errorMsg = $"Error al parsear {sensorDetectado.Nombre}: {ex.Message}";
                }
            }
            else
            {
                errorMsg = $"Trama desconocida: {tramaLimpia}";
            }

            // Invocar eventos fuera de los locks para evitar posibles interbloqueos con el hilo de UI
            if (exito && sensorDetectado != null)
            {
                SensorActualizado?.Invoke(this, new DatosObdRecibidosEventArgs(sensorDetectado, valorReal));
            }
            else if (errorMsg != null)
            {
                ErrorOcurrido?.Invoke(this, errorMsg);
            }

            lock (_stateLock)
            {
                AvanzarIndiceSensor();
                PedirSiguienteSensor();
            }
        }

        private void AvanzarIndiceSensor()
        {
            _sensorActualIndex += 1;
            if (_sensorActualIndex > _sensores.Count - 1)
            {
                _sensorActualIndex = 0;
                CicloCompletado?.Invoke(this, EventArgs.Empty);
            }
        }

        private void WatchdogCallback(object? state)
        {
            lock (_stateLock)
            {
                if (_elmPort == null || !_elmPort.IsOpen) return;

                ObdSensor sensorFallido = _sensores[_sensorActualIndex];
                string msg = $"[Watchdog] Timeout esperando respuesta de {sensorFallido.Nombre}. Reintentando con el siguiente...";

                AvanzarIndiceSensor();
                PedirSiguienteSensor();

                // Invocar evento de error de forma asíncrona
                Task.Run(() => ErrorOcurrido?.Invoke(this, msg));
            }
        }

        private byte[] StringToByteArray(string hex)
        {
            int numberChars = hex.Length;
            if (numberChars % 2 != 0)
            {
                hex = hex.Substring(0, numberChars - 1);
                numberChars = hex.Length;
            }
            byte[] bytes = new byte[numberChars / 2];
            for (int i = 0; i < numberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }
    }
}
