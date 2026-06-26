# CarStudio 🚗📊

**CarStudio** es una herramienta de diagnóstico automotriz y cuadro de mandos (dashboard) en tiempo real desarrollada en **C# con WinForms** y **.NET 8.0**. El proyecto nació para solucionar problemas de lectura de parámetros OBD-II utilizando un escáner **ELM327 Bluetooth** y evolucionó en una aplicación de telemetría visual con análisis de diagnóstico inteligente potenciado por Inteligencia Artificial (Google Gemini).

El objetivo principal de este repositorio es servir como **proyecto de referencia e implementación base** para desarrolladores y entusiastas del mundo automotriz que deseen entender la comunicación OBD-II, crear dashboards visuales y aplicar IA para el diagnóstico vehicular. ¡Siéntete libre de tomarlo, modificarlo y expandirlo!

---

## ✨ Características Principales

*   🔌 **Conexión Serie/Bluetooth con ELM327**: Inicialización estable y lectura cíclica mediante comandos AT estándar (`AT Z`, `AT E0`, `AT SP 0`).
*   📈 **Dashboard en Tiempo Real**: Visualización de los sensores mediante indicadores de tipo aguja y gráficos dinámicos integrados gracias a `LiveChartsCore.SkiaSharpView.WinForms`.
*   📁 **Datalogger (CSV)**: Registro en tiempo real de los parámetros escaneados a un archivo `.csv` para su posterior análisis.
*   🤖 **Diagnóstico Inteligente con IA (Gemini 2.5 Flash)**: Envía de forma segura los archivos de registro CSV a la API de Gemini para obtener un análisis experto que detalla:
    1.  **Salud del Catalizador**: Comparación de oscilaciones entre sensores de oxígeno Pre-Cat (S1) y Post-Cat (S2).
    2.  **Ajustes de Combustible**: Evaluación de mezclas a corto (STFT) y largo plazo (LTFT) para detectar fugas de vacío u otros problemas.
    3.  **Correlación de Datos**: Comportamiento general de RPM, velocidad y temperatura del refrigerante (termostato).
    4.  **Recomendaciones**: Conclusiones claras y sugerencias de servicio mecánico.

---

## 🛠️ Tecnologías y Librerías Utilizadas

*   **Lenguaje**: C# (.NET 8.0 Windows)
*   **Interfaz Gráfica**: Windows Forms (Double Buffered para evitar parpadeos)
*   **Visualización de Gráficos**: [LiveChartsCore.SkiaSharpView.WinForms](https://github.com/beto-rodriguez/LiveCharts2) (v2.0.5)
*   **Comunicación Serie**: `System.IO.Ports` para interactuar con el puerto COM virtual del adaptador Bluetooth.
*   **IA de Análisis**: API de Google Gemini (`gemini-2.5-flash` vía peticiones HTTP seguras).

---

## 🚀 Requisitos e Instalación

### Prerrequisitos
1.  **Entorno**: Windows con [.NET 8.0 SDK](https://dotnet.microsoft.com/es-es/download/dotnet/8.0) instalado.
2.  **IDE**: [Visual Studio 2022](https://visualstudio.microsoft.com/es/) (con la carga de trabajo de desarrollo de escritorio de .NET).
3.  **Hardware**: Adaptador OBD-II ELM327 Bluetooth emparejado con tu computadora (esto creará puertos COM virtuales, por ejemplo, `COM8`).
4.  **API Key de Gemini** (Opcional): Si deseas utilizar la función de diagnóstico por IA, puedes obtener una clave gratuita en [Google AI Studio](https://aistudio.google.com/).

### Configuración del Proyecto
1.  Clona este repositorio en tu máquina local:
    ```bash
    git clone https://github.com/tu-usuario/CarStudio.git
    ```
2.  Abre el archivo de solución `CarStudio.sln` en Visual Studio.
3.  Restaura los paquetes NuGet y compila el proyecto.
4.  Encuentra el archivo `appsettings.json` en la raíz del proyecto. Viene preconfigurado con una estructura limpia:
    ```json
    {
      "Configuracion": {
        "PuertoCom": "COM8",
        "BaudRate": "38400",
        "GeminiApiKey": "TU_API_KEY_AQUI"
      }
    }
    ```
    *Nota: Puedes colocar tu API Key directamente en este archivo o ingresarla directamente desde la interfaz gráfica al presionar el botón de análisis de IA, la cual se guardará localmente.*

---

## 📖 Instrucciones de Uso

1.  **Conexión**:
    *   Enciende el motor o pon el auto en contacto.
    *   Ejecuta `CarStudio`.
    *   Selecciona el **Puerto COM** asignado a tu dispositivo ELM327 Bluetooth y la velocidad en baudios correspondiente (comúnmente `38400` o `9600`).
    *   Haz clic en **Conectar**. Los medidores comenzarán a actualizarse en tiempo real.
2.  **Grabar Logs (Datalogger)**:
    *   Una vez conectado, haz clic en **Iniciar Datalogger**.
    *   Selecciona la ubicación donde guardar el archivo `.csv`.
    *   Realiza una prueba de manejo para recolectar datos variados del motor.
    *   Haz clic en **Detener Datalogger** para guardar el archivo.
3.  **Análisis con IA**:
    *   Haz clic en el botón **Analizar con IA**.
    *   Si no has guardado tu API Key de Gemini, la aplicación te solicitará ingresarla.
    *   Selecciona el archivo `.csv` que grabaste previamente.
    *   Espera unos segundos mientras el modelo procesa la información. Se abrirá una ventana de resultados con el reporte mecánico detallado.

---

## 🧪 Pruebas, Simulación y Conexión Real

Para facilitar el desarrollo y verificación de la aplicación sin necesidad de estar conectado a un vehículo real, se puede simular el entorno, o bien configurar una conexión inalámbrica mediante Bluetooth.

### 1. Simulación en Entorno Local (Virtual)

Durante el desarrollo de **CarStudio** se utilizaron las siguientes herramientas para simular las respuestas OBD-II:

*   **[Virtual Serial Port Tools](https://www.hhdsoftware.com/virtual-serial-ports)** (o alternativas libres como [com0com](http://com0com.sourceforge.net/)): Software para crear puentes de puertos serie virtuales conectados entre sí.
*   **[ObdSim](https://icculus.org/obdsim/)**: Un simulador OBD-II por línea de comandos que responde a las consultas estándar de sensores emulando el comportamiento de un motor.

#### Ejemplo de Configuración del Simulador:
1.  **Crear el puente serie**: Mediante *Virtual Serial Port Tools*, crea un par de puertos vinculados (puente COM), por ejemplo: `COM7` <-> `COM8`. Todo lo que se escriba en `COM7` será recibido en `COM8`, y viceversa.
2.  **Iniciar el simulador**: Ejecuta `obdsim` indicándole que escuche en uno de los extremos del puente (en este caso, `COM7`):
    ```bash
    obdsim.exe -w COM7
    ```
3.  **Conectar CarStudio**: Inicia la aplicación, selecciona el extremo opuesto del puente (`COM8`) y haz clic en **Conectar**. El simulador comenzará a responder los comandos OBD enviando datos simulados (RPM, velocidad, etc.) que se verán reflejados en el dashboard en tiempo real.

---

### 2. Conexión Real en Notebook / Laptop vía Bluetooth

Si vas a probar la aplicación directamente en tu vehículo con un escáner ELM327 Bluetooth, sigue estos pasos para configurar el puerto serie virtual:

1.  **Emparejamiento**:
    *   Conecta el escáner ELM327 en el puerto OBD-II del vehículo (generalmente ubicado debajo del volante).
    *   Pon el auto en contacto o arranca el motor.
    *   En Windows, ve a **Configuración > Bluetooth y otros dispositivos** y haz clic en **Agregar dispositivo**.
    *   Selecciona tu adaptador (suele aparecer como *OBDII*, *ELM327* o *Link*). El código de emparejamiento por defecto suele ser `1234` o `0000`.
2.  **Configuración del Puerto COM saliente**:
    *   Abre el **Panel de control** clásico de Windows o busca en la barra de tareas "Configuración de Bluetooth".
    *   Haz clic en **Más opciones de Bluetooth** (abre la ventana flotante de *Configuración de Bluetooth*).
    *   Ve a la pestaña **Puertos COM**.
    *   Identifica cuál es el puerto COM configurado como **Saliente (Outgoing)** asignado al dispositivo OBDII. Si no existe, haz clic en **Agregar**, selecciona **Saliente**, elige tu dispositivo OBDII y haz clic en Aceptar para asignarle un puerto (por ejemplo, `COM8`).
3.  **Conexión en CarStudio**:
    *   Abre la aplicación `CarStudio`.
    *   Selecciona ese puerto COM saliente en la interfaz de usuario.
    *   Establece la velocidad en baudios (normalmente `38400` para Bluetooth) y haz clic en **Conectar**.

---

## 🛠️ ¿Cómo ampliar y personalizar el proyecto?

Este software fue diseñado bajo principios de programación orientada a objetos para facilitar su extensión.

### Añadir Nuevos Sensores OBD-II
Todos los sensores del sistema heredan de la clase abstracta [ObdSensor](file:///C:/IdoSoft/Proyectos/CarStudio/Sensores/ObdSensor.cs). Para añadir un nuevo sensor (por ejemplo, presión de combustible o carga del motor):

1.  Crea una nueva clase en la carpeta `Sensores` que herede de `ObdSensor`.
2.  Define el constructor heredado proporcionando el **Nombre**, el **Comando OBD-II** (PID en hexadecimal), la **Unidad**, los límites esperados y la **Fórmula de Conversión** de bytes.
3.  Implementa el método `CrearGraficoVisual()` utilizando los componentes de LiveChartsCore para definir cómo se mostrará en pantalla.
4.  Implementa el método `ActualizarValor(double nuevoValor)` para actualizar la variable reactiva del gráfico.
5.  Registra la nueva instancia del sensor en el catálogo dinámico dentro de [ObdCatalogo.cs](file:///C:/IdoSoft/Proyectos/CarStudio/ObdCatalogo.cs):
    ```csharp
    public static List<ObdSensor> ObtenerSensoresConfigurados()
    {
        return new List<ObdSensor>
        {
            // ... sensores existentes ...
            new MiNuevoSensor() 
        };
    }
    ```
La interfaz de `CarStudio` acomodará automáticamente el nuevo medidor en el panel principal en su próxima ejecución.

---

## 📄 Licencia

Este proyecto está bajo la Licencia **MIT**. Consulta el archivo [LICENSE](file:///C:/IdoSoft/Proyectos/CarStudio/LICENSE) para obtener más detalles.

---

## 🤝 Contribuciones y Referencia

Este es un proyecto abierto con fines principalmente educativos y de referencia. Si encuentras un error o tienes una idea para mejorarlo (como soporte para comandos multilínea, nuevos sensores, o traducción de protocolos), siéntete libre de abrir un **Pull Request** o registrar un **Issue**.

*¡Creado para entusiastas del software y la mecánica!* 🛠️🚘
