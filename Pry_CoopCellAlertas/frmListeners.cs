using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.IO;
using Pry_CoopCellModel;
using System.Threading;
using System.Xml;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

namespace Pry_CoopCellAlertas
{
    public partial class Form1 : Form
    {
        int vl_cant_trans_send = 0;
        int vl_cant_trans_successfull_dia = 0;
        int vl_cant_trans_failure_dia = 0;

        int vl_cant_trans_failure_tmp = 0;
        //bool vl_conectado_db = false;

        string vl_enter = "\r\n";
        bool vl_semafaro = rojo;
        const bool rojo = false;
        const bool verde = true;
        DataAccess da;

        string gusuario = null;
        string gpass = null;
        string gbase = null;

        string gurl_base = null;
        string gusuariows = null;
        string gpassws = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                recuperar_configuracion();

                da = new DataAccess(gusuario, gpass, gbase);
                labelConexion.Text = "conexion " + gusuario + "@" + gbase;
                textBox_urlresquest.Text = gurl_base;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No ha sido posible establecer la configuración del interface " + ex.Message);
                Envia_Correos(txtcuenta_recibe_alerta.Text,"No ha sido posible establecer la configuración del interface " + ex.Message);
            }
        }

        private void verificar_peticiones()
        {
            try
            {
                if (vl_semafaro == verde)
                {
                    DataTable dtEnvios = da.CCL_Obtener_MSM_x_enviar();
                    if (dtEnvios.Rows.Count > 0)
                    {
                        p_semafaro(rojo);
                        foreach (DataRow row in dtEnvios.Rows)
                        {
                            Int32 vl_secuencia = Int32.Parse(row[0].ToString());
                            string vl_origen = row[2].ToString();
                            string vl_celular = row[3].ToString();
                            string vl_texto = row[4].ToString();

                            if (vl_origen == "TJDB" || vl_origen == "TJDBBV")
                            {
                                p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                            }
                            if (vl_origen == "NUEVALAZOS")
                            {
                                p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                            }
                            if (vl_origen == "CTAMSN")
                            {
                                p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                            }
                            if (vl_origen == "FET")
                            {
                                p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                            }
                            if (vl_origen == "BIENV")
                            {
                                p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                            }
                            if (vl_origen == "CUMPL")
                            {
                                p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                            }
                            if (vl_origen == "AVISO")
                            {
                                p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                            }

                            if (vl_origen == "MORA" || vl_origen == "PREMORA")
                            {
                                var tempo = da.CCL_Obtener_fechahora();
                                int nrangoini = int.Parse(da.CCL_Obtener_parametro("CCL001"));
                                int nrangofin = int.Parse(da.CCL_Obtener_parametro("CCL002"));
                                int nHoraActual = Convert.ToInt32(tempo.ToString("HHmm"));
                                Int32 hora = tempo.Hour;

                                if (nHoraActual >= nrangoini && nHoraActual <= nrangofin)
                                {
                                    p_comunicacion_to_url(vl_secuencia, vl_celular, vl_texto);
                                }
                            }
                        }

                        p_semafaro(verde);
                    }
                }
            }
            catch (Exception ex)
            {
                p_generar_log("Error en " + ex.TargetSite + "  " + ex.Message);
                Envia_Correos(txtcuenta_recibe_alerta.Text, "Error en " + ex.TargetSite + "  " + ex.Message);
                p_semafaro(verde);
            }
        }

        private void p_comunicacion_to_url(Int32 p_secuencia, string p_celular, string p_mensaje)
        {
            string vl_mensaje = null;
            string[] mensaje = p_mensaje.Split(' ');

            foreach (string word in mensaje)
            {
                vl_mensaje = vl_mensaje + word + "+";
            }

            string vl_numero = p_celular;
            //Respaldo de la url feb 2018
            //string s = "http://10.131.200.2/playsms/index.php?app=webservices&ta=pv&u=lsf&p=LaSagradaF01&to=" + vl_numero + "&msg=" + vl_mensaje + "&type=text";

            string s = gurl_base+"?app=webservices&ta=pv&u=" + gusuariows + "&p=" + gpassws + "&to=" + vl_numero + "&msg=" + vl_mensaje + "&type=text";
            string vl_url = s;

            bool vl_resultado_conexion = false;
            HttpWebRequest request = null;

            try
            {
                p_contar_actividad("sending", p_secuencia);
                request = (HttpWebRequest)WebRequest.Create(vl_url);
                ///request.Proxy = pr;  // no ocupo proxy, pero hay que quitarlo de la configuracion del IE
                request.Method = "POST";
                request.ContentType = "text/xml; charset=utf-8";
                request.Accept = "text/xml";

                #region codigo para insertar algo en el reques
                //Write Request Bytes To Stream 
                //byte[] outByte = System.Text.Encoding.ASCII.GetBytes(vl_xml);
                //request.ContentLength = outByte.Length;
                //Stream outputStream = request.GetRequestStream();
                //outputStream.Write(outByte, 0, outByte.Length);
                #endregion

                p_generar_log("");
                p_generar_log(DateTime.Now.ToString() + " Url Enviada -> " + vl_url);
                vl_resultado_conexion = true;
                da.CCL_Actualizar_trans_como_enviada(p_secuencia);
            }
            catch (Exception ex)
            {
                p_generar_log(DateTime.Now.ToString() + " " + ex.Message);
                Envia_Correos(txtcuenta_recibe_alerta.Text, DateTime.Now.ToString() + " " + ex.Message);
                vl_resultado_conexion = false;
                p_contar_actividad("failure", p_secuencia);
                da.CCL_Actualizar_trans_como_expirada(p_secuencia);
                p_semafaro(verde);
            }

            if (vl_resultado_conexion)
            {
                ///Read Response Bytes From Stream 
                HttpWebResponse webResponse = (HttpWebResponse)request.GetResponse();
                string statusCode = webResponse.StatusCode.ToString();
                StreamReader sr = new StreamReader(webResponse.GetResponseStream(), System.Text.Encoding.ASCII);
                string vl_response_todomovil = sr.ReadToEnd().ToString();
                webResponse.Close();
                sr.Close();

                //string vl_response_todomovil = "OK 0,c8ed6377f8e1196f34cb46f28c573431-"+p_secuencia.ToString();
                //Thread.Sleep(2000);

                p_generar_log("Respuesta -> " + vl_response_todomovil);
                p_contar_actividad("successful", p_secuencia);
                da.CCL_Actualizar_trans_respuesta(p_secuencia, vl_response_todomovil);
            }
        }

        private void p_expirar_petenciones_viejas_uso_tarjeta()
        {
            da.CCL_expirar_peticiones_viejas();
        }

        #region Utilidades
        private void p_contar_actividad(string pa_evento, int pa_secuencia)
        {
            if (pa_evento == "sending")
            {
                ++vl_cant_trans_send;
                txtCant_tran_enviadas.Text = vl_cant_trans_send.ToString();
            }
            if (pa_evento == "successful")
            {
                vl_cant_trans_failure_tmp = 0;
                ++vl_cant_trans_successfull_dia;
                txtCant_tran_successful.Text = vl_cant_trans_successfull_dia.ToString();
            }
            if (pa_evento == "failure")
            {
                ++vl_cant_trans_failure_tmp;
                ++vl_cant_trans_failure_dia;
                txtCant_tran_failure.Text = vl_cant_trans_failure_dia.ToString();
            }
            if (vl_cant_trans_failure_tmp >= 3)
            {
                if (checkBox_activar_alertas.Checked)
                {
                    Envia_Correos(txtcuenta_recibe_alerta.Text, "<HTML><BODY>El Interface Tigo comunica que hay transacciones de envio que no se respondieron, verificar si hay comunicacion con la Ip " + DateTime.Now.ToString() + "</BODY></HTML>");
                }
            }
        }

        private void p_semafaro(bool pa_color)
        {
            if (pa_color == verde)
            {
                vl_semafaro = verde;
                labelSemaforo.Image = imageList1.Images[1];
                Application.DoEvents();
            }
            if (pa_color == rojo)
            {
                vl_semafaro = rojo;
                labelSemaforo.Image = imageList1.Images[0];
                Application.DoEvents();
            }
        }

        private void p_generar_log(string pa_texto)
        {
            string vl_file = Application.StartupPath + "\\logs\\" + "CCL_" + DateTime.Now.ToString("ddMMyyyy") + ".trc";
            TextBox_log.AppendText(pa_texto + vl_enter);
            TextBox_log.SelectionStart = TextBox_log.Text.Length;
            TextBox_log.ScrollToCaret();
            TextBox_log.Refresh();

            if (File.Exists(vl_file))
            {
                StreamWriter sw;
                sw = File.AppendText(vl_file);
                sw.WriteLine(pa_texto);
                sw.Close();
            }
            else
            {
                StreamWriter sw = new StreamWriter(vl_file);
                sw.Close();
                sw.Dispose();
                sw = File.AppendText(vl_file);
                sw.WriteLine(pa_texto);
                sw.Close();
            }
        }

        private void p_send_email(string pa_subject, string pa_body)
        {
            //try
            //{
            //    MailMessage oMsg = new MailMessage();
            //    oMsg.From = txtCuenta_reporta.Text;
            //    oMsg.To = txtcuenta_recibe_alerta.Text;
            //    oMsg.Subject = pa_subject;
            //    oMsg.BodyFormat = MailFormat.Html;
            //    oMsg.Body = pa_body;
            //    // Para adjunto--------------------------
            //    //String sFile = @"C:\temp\Hello.txt";
            //    //String sFile = @""+pa_adjunto;
            //    //MailAttachment oAttch = new MailAttachment(sFile, MailEncoding.Base64);
            //    //oMsg.Attachments.Add(oAttch);
            //    //-----------------------
            //    SmtpMail.SmtpServer = txtServidor_smtp.Text;
            //    SmtpMail.Send(oMsg);
            //    oMsg = null;
            //    //oAttch = null;
            //    p_generar_log(DateTime.Now.ToString() + " correo enviado satisfactoriamente ");
            //}
            //catch (Exception e)
            //{
            //    p_generar_log(e.Message);
            //}
        }

        private void recuperar_configuracion()
        {
            try //Si el archivo *.xml no existe
            {
                try
                {
                    XmlReader r = XmlReader.Create("Config_coopcel.xml");
                    r.ReadStartElement("CCL_Config");
                    gusuario = r.ReadElementString();
                    gpass = Program.desencriptar(r.ReadElementString(), "Coops4f4Inform4tic4Oficin4Princi");
                    gusuariows = r.ReadElementString();
                    gpassws = Program.desencriptar(r.ReadElementString().Trim(), "Coops4f4Inform4tic4Oficin4Princi").Replace("\0", "");
                    gbase = r.ReadElementString();
                    gurl_base = r.ReadElementString();
                    string t4 = r.ReadElementString();
                    r.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se encontró el archivo de configuración del Inteface de Coopcel: " + ex.Message, "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        private void timer_peticiones_Tick(object sender, EventArgs e)
        {
            verificar_peticiones();
        }

        private void button_iniciar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(gbase) && string.IsNullOrEmpty(gusuario) && string.IsNullOrEmpty(gpass))
                {
                    MessageBox.Show("No se tiene información de conexión a la base de datos..");
                    return;
                }

                if (string.IsNullOrEmpty(gusuariows) && string.IsNullOrEmpty(gpassws))
                {
                    MessageBox.Show("No se tiene información del usuario del servidor remoto o sevicio web");
                    return;
                }
                
                button_iniciar.Enabled = false;
                button_detener.Enabled = true;
                button_salir.Enabled = false;

                p_expirar_petenciones_viejas_uso_tarjeta();

                p_semafaro(verde);
                timer_peticiones.Enabled = true;
                //timer_verificar_ping.Enabled = true;

                try
                {
                    // da.CCL_expirar_peticiones_viejas();
                    p_generar_log(DateTime.Now.ToString() + "Transacciones viejas expiradas");
                    p_generar_log("");
                }
                catch (Exception ex)
                {
                    p_generar_log(ex.Message);
                }

                p_generar_log(DateTime.Now.ToString() + " Iniciando a escuchar peticiones de mensajes ...! ");
                p_generar_log("");

                Envia_Correos(txtcuenta_recibe_alerta.Text, "<HTML><BODY>Se Ha iniciado la interfaz de manera manual " + DateTime.Now.ToString() + "</BODY></HTML>");

            }
            catch (Exception se)
            {
                p_generar_log(se.Message);
                Envia_Correos(txtcuenta_recibe_alerta.Text, se.Message);
                MessageBox.Show(se.Message);
            }
        }

        private void button_detener_Click(object sender, EventArgs e)
        {
            try
            {
                p_semafaro(rojo);
                button_iniciar.Enabled = true;
                button_detener.Enabled = false;
                button_salir.Enabled = true;

                Envia_Correos(txtcuenta_recibe_alerta.Text, "<HTML><BODY>Se Ha detenido la interfaz de manera manual " + DateTime.Now.ToString() + "</BODY></HTML>");

                timer_peticiones.Enabled = false;
                p_generar_log(DateTime.Now.ToString() + " Escuchador detenido! ");
                Envia_Correos(txtcuenta_recibe_alerta.Text, DateTime.Now.ToString() + " Escuchador detenido! ");
                p_generar_log("");
            }
            catch (Exception se)
            {
                p_generar_log(se.Message);
                MessageBox.Show(se.Message);
            }
        }

        private void button_salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button_configuracion_Click(object sender, EventArgs e)
        {
            /*var tempo = da.CCL_Obtener_fechahora();
            int nrangoini = 800;
            int nrangofin = 1930;
            int nHoraActual = Convert.ToInt32(tempo.ToString("HHmm"));
            Int32 hora = tempo.Hour;
            if (nHoraActual >= nrangoini && nHoraActual <= nrangofin)
            {
                MessageBox.Show(tempo.ToString() + " en horario", nrangoini.ToString() + " a " + nrangofin.ToString());
            }
            else
            {
                MessageBox.Show(tempo.ToString() + " fuera de horario", nrangoini.ToString() + " a " + nrangofin.ToString());
            }*/
            frmConfiguracion forma = new frmConfiguracion();
            forma.ShowDialog();
        }

        private void button_about_Click(object sender, EventArgs e)
        {
            frmAcerca_de forma = new frmAcerca_de();
            forma.ShowDialog();
        }

        private void label4_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show(gurl_base+"?app=webservices&ta=pv&u=" + gusuariows + "&p=" + gpassws + "&to=numero a que se envia" + "&msg=" + "texto del mensaje"+ "&type=text");
        }

        public void Envia_Correos(string vDestinatario, string vMensajeCorreo)
        {
            try
            {
                MailMessage oMsg = new MailMessage();

                string correo = "notificaciones01@coopsafa.hn";
                string clave = "RDig:549gGe+6u]G8(";

                if (string.IsNullOrEmpty(vDestinatario))
                {
                    vDestinatario = "remesas_gestiones@sagradafamilia.hn";
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                oMsg.From = new MailAddress(correo);
                oMsg.To.Add(vDestinatario);
                oMsg.To.Add("luis_sosa@sagradafamilia.hn");
                oMsg.To.Add("luis_aguilar@sagradafamilia.hn");
                oMsg.To.Add("luis_galo@sagradafamilia.hn");
                //oMsg.To.Add("diego_colindres@sagradafamilia.hn");

                oMsg.Subject = "Notificaciones TodoMovil";
                oMsg.IsBodyHtml = true;
                oMsg.Body = "<HTML><BODY> " + vMensajeCorreo + "</BODY></HTML>";

                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(oMsg.Body, null, "text/html");
                oMsg.AlternateViews.Add(htmlView);

                SmtpClient client = new SmtpClient("correo.sagradafamilia.hn", 587);
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new System.Net.NetworkCredential(correo, clave);

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                client.Send(oMsg);
                oMsg.Dispose();
                oMsg = null;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

    }
}
