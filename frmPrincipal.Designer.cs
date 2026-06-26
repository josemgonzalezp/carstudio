namespace CarStudio
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnAnalizarIA = new Button();
            btnDatalogger = new Button();
            btnDesconectar = new Button();
            btnConectar = new Button();
            cbBaudRate = new ComboBox();
            label8 = new Label();
            cbPuertoCom = new ComboBox();
            label7 = new Label();
            barraEstado = new StatusStrip();
            beEstadoConexion = new ToolStripStatusLabel();
            beError = new ToolStripStatusLabel();
            tablaGraficos = new TableLayoutPanel();
            groupBox1.SuspendLayout();
            barraEstado.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAnalizarIA);
            groupBox1.Controls.Add(btnDatalogger);
            groupBox1.Controls.Add(btnDesconectar);
            groupBox1.Controls.Add(btnConectar);
            groupBox1.Controls.Add(cbBaudRate);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(cbPuertoCom);
            groupBox1.Controls.Add(label7);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(10, 10);
            groupBox1.Margin = new Padding(10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(892, 62);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            // 
            // btnAnalizarIA
            // 
            btnAnalizarIA.Location = new Point(850, 16);
            btnAnalizarIA.Name = "btnAnalizarIA";
            btnAnalizarIA.Size = new Size(140, 29);
            btnAnalizarIA.TabIndex = 19;
            btnAnalizarIA.Text = "Analizar con IA";
            btnAnalizarIA.UseVisualStyleBackColor = true;
            btnAnalizarIA.Click += btnAnalizarIA_Click;
            // 
            // btnDatalogger
            // 
            btnDatalogger.Location = new Point(700, 16);
            btnDatalogger.Name = "btnDatalogger";
            btnDatalogger.Size = new Size(140, 29);
            btnDatalogger.TabIndex = 18;
            btnDatalogger.Text = "Iniciar Datalogger";
            btnDatalogger.UseVisualStyleBackColor = true;
            btnDatalogger.Click += btnDatalogger_Click;
            // 
            // btnDesconectar
            // 
            btnDesconectar.Location = new Point(585, 16);
            btnDesconectar.Name = "btnDesconectar";
            btnDesconectar.Size = new Size(105, 29);
            btnDesconectar.TabIndex = 17;
            btnDesconectar.Text = "Desconectar";
            btnDesconectar.UseVisualStyleBackColor = true;
            btnDesconectar.Click += btnDesconectar_Click;
            // 
            // btnConectar
            // 
            btnConectar.Location = new Point(480, 16);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(95, 29);
            btnConectar.TabIndex = 16;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            btnConectar.Click += btnConectar_Click;
            // 
            // cbBaudRate
            // 
            cbBaudRate.FormattingEnabled = true;
            cbBaudRate.Items.AddRange(new object[] { "9600", "38400", "115200" });
            cbBaudRate.Location = new Point(340, 18);
            cbBaudRate.Name = "cbBaudRate";
            cbBaudRate.Size = new Size(120, 26);
            cbBaudRate.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(260, 22);
            label8.Name = "label8";
            label8.Size = new Size(73, 18);
            label8.TabIndex = 14;
            label8.Text = "Velocidad:";
            // 
            // cbPuertoCom
            // 
            cbPuertoCom.FormattingEnabled = true;
            cbPuertoCom.Items.AddRange(new object[] { "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9" });
            cbPuertoCom.Location = new Point(110, 18);
            cbPuertoCom.Name = "cbPuertoCom";
            cbPuertoCom.Size = new Size(130, 26);
            cbPuertoCom.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 22);
            label7.Name = "label7";
            label7.Size = new Size(92, 18);
            label7.TabIndex = 12;
            label7.Text = "Puerto COM:";
            // 
            // barraEstado
            // 
            barraEstado.Items.AddRange(new ToolStripItem[] { beEstadoConexion, beError });
            barraEstado.Location = new Point(10, 523);
            barraEstado.Name = "barraEstado";
            barraEstado.Size = new Size(892, 22);
            barraEstado.TabIndex = 13;
            barraEstado.Text = "statusStrip1";
            // 
            // beEstadoConexion
            // 
            beEstadoConexion.Name = "beEstadoConexion";
            beEstadoConexion.Size = new Size(118, 17);
            beEstadoConexion.Text = "toolStripStatusLabel1";
            // 
            // beError
            // 
            beError.Name = "beError";
            beError.Size = new Size(118, 17);
            beError.Text = "toolStripStatusLabel1";
            // 
            // tablaGraficos
            // 
            tablaGraficos.ColumnCount = 4;
            tablaGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tablaGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tablaGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tablaGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tablaGraficos.Dock = DockStyle.Fill;
            tablaGraficos.Location = new Point(10, 72);
            tablaGraficos.Name = "tablaGraficos";
            tablaGraficos.RowCount = 2;
            tablaGraficos.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tablaGraficos.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tablaGraficos.Size = new Size(892, 451);
            tablaGraficos.TabIndex = 14;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 600);
            Controls.Add(tablaGraficos);
            Controls.Add(barraEstado);
            Controls.Add(groupBox1);
            Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPrincipal";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CarStudio";
            WindowState = FormWindowState.Maximized;
            Load += frmPrincipal_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Timer timerLectura;
        private GroupBox groupBox1;
        private Label label7;
        private ComboBox cbPuertoCom;
        private ComboBox cbBaudRate;
        private Label label8;
        private Button btnConectar;
        private Button btnDesconectar;
        private Button btnDatalogger;
        private Button btnAnalizarIA;
        private StatusStrip barraEstado;
        private ToolStripStatusLabel beEstadoConexion;
        private ToolStripStatusLabel beError;
        private TableLayoutPanel tablaGraficos;
    }
}