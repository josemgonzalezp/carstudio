using CarStudio.Sensores;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarStudio
{
    public partial class frmPrincipal : Form
    {
        private readonly List<ObdSensor> _sensores;
        private readonly GestorObdSerial _gestorObd;
        private readonly GestorConfiguracion _gestorConfig = new GestorConfiguracion();

        // Variables de Datalogger
        private bool _dataloggerActivo = false;
        private string _rutaArchivoLog = string.Empty;
        private StreamWriter? _logWriter;
        private readonly object _logLock = new object();
        private readonly ConcurrentDictionary<string, double> _lecturasDatalogger = new ConcurrentDictionary<string, double>();

        public frmPrincipal()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            _sensores = ObdCatalogo.ObtenerSensoresConfigurados();
            InicializarDashboard();

            // Instanciar el gestor OBD y suscribir los eventos
            _gestorObd = new GestorObdSerial(_sensores);
            _gestorObd.SensorActualizado += GestorObd_SensorActualizado;
            _gestorObd.ErrorOcurrido += GestorObd_ErrorOcurrido;
            _gestorObd.CicloCompletado += GestorObd_CicloCompletado;
        }

        private void InicializarDashboard()
        {
            int col = 0;
            int row = 0;

            foreach (ObdSensor sensor in _sensores)
            {
                System.Windows.Forms.Control medidorUI = sensor.CrearMedidorVisual();
                medidorUI.Dock = System.Windows.Forms.DockStyle.Fill;

                tablaGraficos.Controls.Add(medidorUI, col, row);
                medidorUI.BringToFront();
                if (col >= tablaGraficos.ColumnCount - 1)
                {
                    row++;
                    col = 0;
                }
                else
                {
                    col++;
                }
            }
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            beError.Text = string.Empty;
            beEstadoConexion.Text = "No Conectado";
            btnDesconectar.Enabled = false;
            btnDatalogger.Enabled = false;

            var configCargada = _gestorConfig.Cargar();
            if (configCargada != null)
            {
                cbPuertoCom.SelectedItem = configCargada.Configuracion.PuertoCom;
                cbBaudRate.SelectedItem = configCargada.Configuracion.BaudRate;
            }
        }

        private async void btnConectar_Click(object sender, EventArgs e)
        {
            string puerto = cbPuertoCom.SelectedItem?.ToString();
            string baudStr = cbBaudRate.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(puerto) || string.IsNullOrEmpty(baudStr))
            {
                beError.Text = "Seleccione puerto y velocidad antes de conectar.";
                return;
            }

            btnConectar.Enabled = false;
            btnDesconectar.Enabled = false;
            btnDatalogger.Enabled = false;
            cbPuertoCom.Enabled = false;
            cbBaudRate.Enabled = false;
            beEstadoConexion.Text = "Conectando";
            beError.Text = string.Empty;

            int baudrate = Convert.ToInt32(baudStr);

            try
            {
                // Ejecutamos la conexión e inicialización del puerto en un hilo secundario
                // para que no congele la UI durante los Sleeps de inicialización
                await Task.Run(() => _gestorObd.Conectar(puerto, baudrate));

                beEstadoConexion.Text = "Conectado";
                btnDesconectar.Enabled = true;
                btnDatalogger.Enabled = true; // Activar datalogger al conectar
                _gestorConfig.Guardar(puerto, baudStr);
            }
            catch (Exception ex)
            {
                beEstadoConexion.Text = "No Conectado";
                beError.Text = $"Error de conexión: {ex.Message}";
                btnConectar.Enabled = true;
                btnDesconectar.Enabled = false;
                btnDatalogger.Enabled = false;
                cbPuertoCom.Enabled = true;
                cbBaudRate.Enabled = true;
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            DetenerLogging();
            ActualizarEstadoBotonDatalogger();

            _gestorObd.Desconectar();

            beEstadoConexion.Text = "No Conectado";
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;
            btnDatalogger.Enabled = false;
            cbPuertoCom.Enabled = true;
            cbBaudRate.Enabled = true;
        }

        private void btnDatalogger_Click(object sender, EventArgs e)
        {
            if (!_dataloggerActivo)
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Title = "Guardar Registro de Datos OBD-II (CSV)";
                    sfd.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
                    sfd.FileName = $"datalogger_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            IniciarLogging(sfd.FileName);
                            ActualizarEstadoBotonDatalogger();
                            beError.Text = "Datalogger iniciado.";
                        }
                        catch (Exception ex)
                        {
                            beError.Text = $"Error al iniciar Datalogger: {ex.Message}";
                        }
                    }
                }
            }
            else
            {
                DetenerLogging();
                ActualizarEstadoBotonDatalogger();
                beError.Text = "Datalogger detenido y guardado.";
            }
        }

        private async void btnAnalizarIA_Click(object sender, EventArgs e)
        {
            var config = _gestorConfig.Cargar();
            string? apiKey = config?.Configuracion?.GeminiApiKey;

            // Solicitar API Key si no está configurada o contiene el texto de plantilla
            if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "TU_API_KEY_AQUI")
            {
                string inputKey = DialogosHelper.ShowInputBox("Configuración de Gemini AI", "Ingrese su Gemini API Key para realizar el análisis:");
                if (string.IsNullOrWhiteSpace(inputKey))
                {
                    beError.Text = "Se requiere una Gemini API Key para el análisis.";
                    return;
                }
                apiKey = inputKey.Trim();
                _gestorConfig.GuardarApiKey(apiKey);
            }

            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar Log OBD-II para análisis con IA";
                ofd.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    btnAnalizarIA.Enabled = false;
                    btnAnalizarIA.Text = "Analizando...";
                    beError.Text = "Enviando logs a Gemini...";

                    try
                    {
                        // Leer el CSV
                        string csvContent = await File.ReadAllTextAsync(ofd.FileName);

                        // Invocar API de Gemini de forma asíncrona
                        var servicio = new ServicioGemini();
                        string resultado = await servicio.GenerarAnalisisLogsAsync(apiKey, csvContent);

                        beError.Text = "Análisis de IA completado.";

                        // Mostrar ventana de reporte
                        var frm = new frmAnalisisIA("Diagnóstico de IA - " + Path.GetFileName(ofd.FileName), resultado);
                        frm.ShowDialog(this);
                    }
                    catch (Exception ex)
                    {
                        beError.Text = $"Error en diagnóstico: {ex.Message}";
                        MessageBox.Show($"Error al generar análisis con IA: {ex.Message}", "Error de Diagnóstico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        btnAnalizarIA.Enabled = true;
                        btnAnalizarIA.Text = "Analizar con IA";
                    }
                }
            }
        }

        private void IniciarLogging(string rutaArchivo)
        {
            lock (_logLock)
            {
                _rutaArchivoLog = rutaArchivo;
                
                bool archivoExiste = File.Exists(rutaArchivo);
                _logWriter = new StreamWriter(rutaArchivo, append: true, encoding: System.Text.Encoding.UTF8);

                // Si el archivo no existía o estaba vacío, escribimos el encabezado CSV
                if (!archivoExiste || new FileInfo(rutaArchivo).Length == 0)
                {
                    var cabeceras = new List<string> { "Fecha/Hora" };
                    cabeceras.AddRange(_sensores.Select(s => s.Nombre));
                    _logWriter.WriteLine(string.Join(",", cabeceras));
                    _logWriter.Flush();
                }

                _lecturasDatalogger.Clear();
                _dataloggerActivo = true;
            }
        }

        private void DetenerLogging()
        {
            lock (_logLock)
            {
                _dataloggerActivo = false;
                if (_logWriter != null)
                {
                    try
                    {
                        _logWriter.Close();
                        _logWriter.Dispose();
                    }
                    catch
                    {
                        // Ignorar errores al cerrar
                    }
                    _logWriter = null;
                }
                _rutaArchivoLog = string.Empty;
            }
        }

        private void ActualizarEstadoBotonDatalogger()
        {
            if (_dataloggerActivo)
            {
                btnDatalogger.Text = "Detener Datalogger";
                btnDatalogger.BackColor = System.Drawing.Color.LightCoral;
                btnDatalogger.ForeColor = System.Drawing.Color.DarkRed;
            }
            else
            {
                btnDatalogger.Text = "Iniciar Datalogger";
                btnDatalogger.UseVisualStyleBackColor = true;
                btnDatalogger.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void GestorObd_SensorActualizado(object? sender, DatosObdRecibidosEventArgs e)
        {
            if (this.IsDisposed) return;

            // Guardar lectura para el datalogger si está activo
            if (_dataloggerActivo)
            {
                _lecturasDatalogger[e.Sensor.Nombre] = e.Valor;
            }

            // Invocamos asíncronamente al hilo de UI para actualizar la pantalla
            this.BeginInvoke(new Action(() =>
            {
                ActualizarPantallaUI(e.Sensor, e.Valor);
            }));
        }

        private void GestorObd_ErrorOcurrido(object? sender, string e)
        {
            if (this.IsDisposed) return;

            // Invocamos asíncronamente al hilo de UI para actualizar la barra de estado
            this.BeginInvoke(new Action(() =>
            {
                beError.Text = e;
            }));
        }

        private void GestorObd_CicloCompletado(object? sender, EventArgs e)
        {
            if (!_dataloggerActivo || string.IsNullOrEmpty(_rutaArchivoLog)) return;

            try
            {
                var valores = new List<string> { DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") };

                foreach (var sensor in _sensores)
                {
                    // Si existe una lectura en este ciclo la extraemos y borramos para el próximo ciclo
                    if (_lecturasDatalogger.TryRemove(sensor.Nombre, out double valor))
                    {
                        valores.Add(valor.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        valores.Add(string.Empty); // Campo vacío si no hubo lectura
                    }
                }

                string linea = string.Join(",", valores);

                lock (_logLock)
                {
                    if (_dataloggerActivo && _logWriter != null)
                    {
                        _logWriter.WriteLine(linea);
                        _logWriter.Flush();
                    }
                }
            }
            catch (Exception ex)
            {
                this.BeginInvoke(new Action(() =>
                {
                    beError.Text = $"Error Datalogger: {ex.Message}";
                }));
            }
        }

        private void ActualizarPantallaUI(ObdSensor sensor, double valor)
        {
            sensor.ActualizarValor(valor);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Detener logger y desconectar al cerrar el formulario
            DetenerLogging();
            _gestorObd?.Desconectar();
            base.OnFormClosing(e);
        }
    }

    public static class DialogosHelper
    {
        public static string ShowInputBox(string titulo, string instruccion, string valorDefecto = "")
        {
            var form = new Form
            {
                Width = 500,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = titulo,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false
            };

            var textLabel = new Label { Left = 20, Top = 20, Text = instruccion, Width = 450 };
            var textBox = new TextBox { Left = 20, Top = 45, Width = 450, Text = valorDefecto };

            var confirmation = new Button { Text = "Aceptar", Left = 350, Width = 120, Top = 80, DialogResult = DialogResult.OK };
            confirmation.Click += (sender, e) => { form.Close(); };

            form.Controls.Add(textBox);
            form.Controls.Add(confirmation);
            form.Controls.Add(textLabel);
            form.AcceptButton = confirmation;

            return form.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
        }
    }
}
