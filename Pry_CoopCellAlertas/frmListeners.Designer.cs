namespace Pry_CoopCellAlertas
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.checkBox_activar_alertas = new System.Windows.Forms.CheckBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtServidor_smtp = new System.Windows.Forms.TextBox();
            this.txtcuenta_recibe_alerta = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtCuenta_reporta = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_urlresquest = new System.Windows.Forms.TextBox();
            this.txtIpAddressHost = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button_configuracion = new System.Windows.Forms.Button();
            this.button_about = new System.Windows.Forms.Button();
            this.button_salir = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TextBox_log = new System.Windows.Forms.RichTextBox();
            this.button_detener = new System.Windows.Forms.Button();
            this.button_iniciar = new System.Windows.Forms.Button();
            this.txtCant_tran_failure = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtCant_tran_enviadas = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtCant_tran_successful = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.timer_peticiones = new System.Windows.Forms.Timer(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.labelSemaforo = new System.Windows.Forms.ToolStripStatusLabel();
            this.labelConexion = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Enabled = false;
            this.pictureBox3.Image = global::Pry_CoopCellAlertas.Properties.Resources.Logo_CSF_Negro;
            this.pictureBox3.Location = new System.Drawing.Point(80, 9);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(179, 69);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 169;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Enabled = false;
            this.pictureBox1.Image = global::Pry_CoopCellAlertas.Properties.Resources.logo_movil;
            this.pictureBox1.Location = new System.Drawing.Point(3, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(76, 73);
            this.pictureBox1.TabIndex = 170;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox3.Location = new System.Drawing.Point(608, 5);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(494, 145);
            this.groupBox3.TabIndex = 171;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Info Local";
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.Transparent;
            this.groupBox5.Controls.Add(this.checkBox_activar_alertas);
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Controls.Add(this.txtServidor_smtp);
            this.groupBox5.Controls.Add(this.txtcuenta_recibe_alerta);
            this.groupBox5.Controls.Add(this.label16);
            this.groupBox5.Controls.Add(this.txtCuenta_reporta);
            this.groupBox5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox5.Location = new System.Drawing.Point(18, 19);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(450, 115);
            this.groupBox5.TabIndex = 60;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Servicio SMTP";
            // 
            // checkBox_activar_alertas
            // 
            this.checkBox_activar_alertas.AutoSize = true;
            this.checkBox_activar_alertas.Checked = true;
            this.checkBox_activar_alertas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_activar_alertas.Location = new System.Drawing.Point(15, 89);
            this.checkBox_activar_alertas.Name = "checkBox_activar_alertas";
            this.checkBox_activar_alertas.Size = new System.Drawing.Size(147, 17);
            this.checkBox_activar_alertas.TabIndex = 58;
            this.checkBox_activar_alertas.Text = "Activar alertas  por correo";
            this.checkBox_activar_alertas.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            this.label17.Location = new System.Drawing.Point(8, 64);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(100, 20);
            this.label17.TabIndex = 52;
            this.label17.Text = "Cuenta que recibe :";
            // 
            // label14
            // 
            this.label14.Location = new System.Drawing.Point(8, 19);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 20);
            this.label14.TabIndex = 51;
            this.label14.Text = "Servidor ó Ip :";
            // 
            // txtServidor_smtp
            // 
            this.txtServidor_smtp.BackColor = System.Drawing.Color.White;
            this.txtServidor_smtp.Location = new System.Drawing.Point(120, 18);
            this.txtServidor_smtp.Name = "txtServidor_smtp";
            this.txtServidor_smtp.ReadOnly = true;
            this.txtServidor_smtp.Size = new System.Drawing.Size(212, 20);
            this.txtServidor_smtp.TabIndex = 50;
            this.txtServidor_smtp.Text = "correo.sagradafamilia.hn";
            // 
            // txtcuenta_recibe_alerta
            // 
            this.txtcuenta_recibe_alerta.BackColor = System.Drawing.Color.White;
            this.txtcuenta_recibe_alerta.Location = new System.Drawing.Point(121, 64);
            this.txtcuenta_recibe_alerta.Name = "txtcuenta_recibe_alerta";
            this.txtcuenta_recibe_alerta.ReadOnly = true;
            this.txtcuenta_recibe_alerta.Size = new System.Drawing.Size(211, 20);
            this.txtcuenta_recibe_alerta.TabIndex = 48;
            this.txtcuenta_recibe_alerta.Text = "remesas_gestiones@sagradafamilia.hn";
            // 
            // label16
            // 
            this.label16.Location = new System.Drawing.Point(8, 40);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(109, 20);
            this.label16.TabIndex = 47;
            this.label16.Text = "Cuenta que reporta :";
            // 
            // txtCuenta_reporta
            // 
            this.txtCuenta_reporta.BackColor = System.Drawing.Color.White;
            this.txtCuenta_reporta.Location = new System.Drawing.Point(121, 40);
            this.txtCuenta_reporta.Name = "txtCuenta_reporta";
            this.txtCuenta_reporta.ReadOnly = true;
            this.txtCuenta_reporta.Size = new System.Drawing.Size(211, 20);
            this.txtCuenta_reporta.TabIndex = 47;
            this.txtCuenta_reporta.Text = "notificaciones01@coopsafa.hn";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.textBox_urlresquest);
            this.groupBox2.Controls.Add(this.txtIpAddressHost);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox2.Location = new System.Drawing.Point(265, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(315, 145);
            this.groupBox2.TabIndex = 172;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Info Remota";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(10, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 18);
            this.label3.TabIndex = 37;
            this.label3.Text = "IP WebServices";
            // 
            // textBox_urlresquest
            // 
            this.textBox_urlresquest.BackColor = System.Drawing.Color.White;
            this.textBox_urlresquest.Location = new System.Drawing.Point(10, 38);
            this.textBox_urlresquest.Multiline = true;
            this.textBox_urlresquest.Name = "textBox_urlresquest";
            this.textBox_urlresquest.ReadOnly = true;
            this.textBox_urlresquest.Size = new System.Drawing.Size(299, 77);
            this.textBox_urlresquest.TabIndex = 3;
            this.textBox_urlresquest.Text = "http://10.131.200.2/playsms/index.php";
            // 
            // txtIpAddressHost
            // 
            this.txtIpAddressHost.BackColor = System.Drawing.Color.White;
            this.txtIpAddressHost.Location = new System.Drawing.Point(120, 120);
            this.txtIpAddressHost.Multiline = true;
            this.txtIpAddressHost.Name = "txtIpAddressHost";
            this.txtIpAddressHost.ReadOnly = true;
            this.txtIpAddressHost.Size = new System.Drawing.Size(189, 20);
            this.txtIpAddressHost.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(10, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 20);
            this.label4.TabIndex = 1;
            this.label4.Text = "Url Webservices";
            this.label4.DoubleClick += new System.EventHandler(this.label4_DoubleClick);
            // 
            // button_configuracion
            // 
            this.button_configuracion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_configuracion.AutoEllipsis = true;
            this.button_configuracion.BackColor = System.Drawing.Color.YellowGreen;
            this.button_configuracion.BackgroundImage = global::Pry_CoopCellAlertas.Properties.Resources.bk_keyboard;
            this.button_configuracion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_configuracion.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_configuracion.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button_configuracion.Location = new System.Drawing.Point(1012, 322);
            this.button_configuracion.Name = "button_configuracion";
            this.button_configuracion.Size = new System.Drawing.Size(135, 36);
            this.button_configuracion.TabIndex = 189;
            this.button_configuracion.Text = "&Configuración";
            this.button_configuracion.UseVisualStyleBackColor = false;
            this.button_configuracion.Click += new System.EventHandler(this.button_configuracion_Click);
            // 
            // button_about
            // 
            this.button_about.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_about.AutoEllipsis = true;
            this.button_about.BackColor = System.Drawing.Color.YellowGreen;
            this.button_about.BackgroundImage = global::Pry_CoopCellAlertas.Properties.Resources.bk_keyboard;
            this.button_about.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_about.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_about.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button_about.Location = new System.Drawing.Point(1012, 364);
            this.button_about.Name = "button_about";
            this.button_about.Size = new System.Drawing.Size(135, 34);
            this.button_about.TabIndex = 190;
            this.button_about.Text = "&Acerca del Producto";
            this.button_about.UseVisualStyleBackColor = false;
            this.button_about.Click += new System.EventHandler(this.button_about_Click);
            // 
            // button_salir
            // 
            this.button_salir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_salir.AutoEllipsis = true;
            this.button_salir.BackColor = System.Drawing.Color.YellowGreen;
            this.button_salir.BackgroundImage = global::Pry_CoopCellAlertas.Properties.Resources.bk_keyboard;
            this.button_salir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_salir.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_salir.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button_salir.Image = global::Pry_CoopCellAlertas.Properties.Resources.button_salir;
            this.button_salir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_salir.Location = new System.Drawing.Point(1012, 404);
            this.button_salir.Name = "button_salir";
            this.button_salir.Size = new System.Drawing.Size(135, 45);
            this.button_salir.TabIndex = 188;
            this.button_salir.Text = "&Salir";
            this.button_salir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_salir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_salir.UseVisualStyleBackColor = false;
            this.button_salir.Click += new System.EventHandler(this.button_salir_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 266);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 18);
            this.label6.TabIndex = 187;
            this.label6.Text = "Conectado a :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 294);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(164, 20);
            this.label5.TabIndex = 186;
            this.label5.Text = "Log de Intercambio";
            // 
            // TextBox_log
            // 
            this.TextBox_log.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TextBox_log.BackColor = System.Drawing.Color.White;
            this.TextBox_log.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_log.Location = new System.Drawing.Point(9, 322);
            this.TextBox_log.Name = "TextBox_log";
            this.TextBox_log.ReadOnly = true;
            this.TextBox_log.Size = new System.Drawing.Size(996, 170);
            this.TextBox_log.TabIndex = 191;
            this.TextBox_log.Text = "";
            // 
            // button_detener
            // 
            this.button_detener.BackColor = System.Drawing.Color.YellowGreen;
            this.button_detener.BackgroundImage = global::Pry_CoopCellAlertas.Properties.Resources.bk_keyboard;
            this.button_detener.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_detener.Enabled = false;
            this.button_detener.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_detener.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button_detener.Image = global::Pry_CoopCellAlertas.Properties.Resources.button_detener;
            this.button_detener.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_detener.Location = new System.Drawing.Point(155, 216);
            this.button_detener.Name = "button_detener";
            this.button_detener.Size = new System.Drawing.Size(153, 45);
            this.button_detener.TabIndex = 185;
            this.button_detener.Text = "&Detener Listener";
            this.button_detener.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_detener.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_detener.UseVisualStyleBackColor = false;
            this.button_detener.Click += new System.EventHandler(this.button_detener_Click);
            // 
            // button_iniciar
            // 
            this.button_iniciar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button_iniciar.BackgroundImage = global::Pry_CoopCellAlertas.Properties.Resources.bk_keyboard;
            this.button_iniciar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_iniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_iniciar.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_iniciar.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button_iniciar.Image = global::Pry_CoopCellAlertas.Properties.Resources.button_iniciar;
            this.button_iniciar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_iniciar.Location = new System.Drawing.Point(3, 216);
            this.button_iniciar.Name = "button_iniciar";
            this.button_iniciar.Size = new System.Drawing.Size(153, 45);
            this.button_iniciar.TabIndex = 184;
            this.button_iniciar.Text = "&Iniciar Listener";
            this.button_iniciar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_iniciar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button_iniciar.UseVisualStyleBackColor = false;
            this.button_iniciar.Click += new System.EventHandler(this.button_iniciar_Click);
            // 
            // txtCant_tran_failure
            // 
            this.txtCant_tran_failure.BackColor = System.Drawing.Color.White;
            this.txtCant_tran_failure.Location = new System.Drawing.Point(126, 105);
            this.txtCant_tran_failure.Name = "txtCant_tran_failure";
            this.txtCant_tran_failure.ReadOnly = true;
            this.txtCant_tran_failure.Size = new System.Drawing.Size(56, 20);
            this.txtCant_tran_failure.TabIndex = 197;
            this.txtCant_tran_failure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Location = new System.Drawing.Point(126, 91);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 18);
            this.label8.TabIndex = 196;
            this.label8.Text = "No Respon.";
            // 
            // txtCant_tran_enviadas
            // 
            this.txtCant_tran_enviadas.BackColor = System.Drawing.Color.White;
            this.txtCant_tran_enviadas.Location = new System.Drawing.Point(2, 105);
            this.txtCant_tran_enviadas.Name = "txtCant_tran_enviadas";
            this.txtCant_tran_enviadas.ReadOnly = true;
            this.txtCant_tran_enviadas.Size = new System.Drawing.Size(56, 20);
            this.txtCant_tran_enviadas.TabIndex = 193;
            this.txtCant_tran_enviadas.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(2, 91);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 18);
            this.label9.TabIndex = 192;
            this.label9.Text = "Enviadas :";
            // 
            // txtCant_tran_successful
            // 
            this.txtCant_tran_successful.BackColor = System.Drawing.Color.White;
            this.txtCant_tran_successful.Location = new System.Drawing.Point(64, 105);
            this.txtCant_tran_successful.Name = "txtCant_tran_successful";
            this.txtCant_tran_successful.ReadOnly = true;
            this.txtCant_tran_successful.Size = new System.Drawing.Size(56, 20);
            this.txtCant_tran_successful.TabIndex = 195;
            this.txtCant_tran_successful.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Location = new System.Drawing.Point(64, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 18);
            this.label10.TabIndex = 194;
            this.label10.Text = "Respon.";
            // 
            // timer_peticiones
            // 
            this.timer_peticiones.Interval = 3000;
            this.timer_peticiones.Tick += new System.EventHandler(this.timer_peticiones_Tick);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "semaforo_rojo.png");
            this.imageList1.Images.SetKeyName(1, "semaforo_verde.png");
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelSemaforo,
            this.labelConexion});
            this.statusStrip1.Location = new System.Drawing.Point(0, 507);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1154, 22);
            this.statusStrip1.TabIndex = 198;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // labelSemaforo
            // 
            this.labelSemaforo.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.labelSemaforo.Name = "labelSemaforo";
            this.labelSemaforo.Size = new System.Drawing.Size(0, 17);
            // 
            // labelConexion
            // 
            this.labelConexion.Name = "labelConexion";
            this.labelConexion.Size = new System.Drawing.Size(16, 17);
            this.labelConexion.Text = ":::";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BackgroundImage = global::Pry_CoopCellAlertas.Properties.Resources.fondo_formu02;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1154, 529);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.txtCant_tran_failure);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtCant_tran_enviadas);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtCant_tran_successful);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.button_configuracion);
            this.Controls.Add(this.button_about);
            this.Controls.Add(this.button_salir);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TextBox_log);
            this.Controls.Add(this.button_detener);
            this.Controls.Add(this.button_iniciar);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox3);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Interface CoopCell Notificaciones y Alertas ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox checkBox_activar_alertas;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtServidor_smtp;
        private System.Windows.Forms.TextBox txtcuenta_recibe_alerta;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtCuenta_reporta;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_urlresquest;
        private System.Windows.Forms.TextBox txtIpAddressHost;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button_configuracion;
        private System.Windows.Forms.Button button_about;
        private System.Windows.Forms.Button button_salir;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox TextBox_log;
        private System.Windows.Forms.Button button_detener;
        private System.Windows.Forms.Button button_iniciar;
        private System.Windows.Forms.TextBox txtCant_tran_failure;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCant_tran_enviadas;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtCant_tran_successful;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Timer timer_peticiones;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel labelSemaforo;
        private System.Windows.Forms.ToolStripStatusLabel labelConexion;
    }
}

