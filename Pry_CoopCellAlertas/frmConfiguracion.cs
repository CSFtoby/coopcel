using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Pry_CoopCellAlertas
{
    public partial class frmConfiguracion : Form
    {
        public frmConfiguracion()
        {
            InitializeComponent();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Actualizar la configuración ?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                XmlWriter w = XmlWriter.Create("Config_coopcel.xml");
                w.WriteStartElement("CCL_Config");                
                w.WriteElementString("usuarioOracle", textBox_usuario_oracle.Text);
                w.WriteElementString("contrasenaOracle", Program.encriptar(textBox_contrasena_oracle.Text,"Coops4f4Inform4tic4Oficin4Princi"));
                w.WriteElementString("Usuarioccl", textBox_usuarioWs.Text);
                w.WriteElementString("passccl",  Program.encriptar(textBox_passWs.Text,"Coops4f4Inform4tic4Oficin4Princi"));
                w.WriteElementString("ServiceName", textBox_service_name.Text);                
                w.WriteElementString("UrlWebservices", txtUrl.Text);
                w.WriteElementString("IpWebServices", txtPort.Text);                
                w.WriteEndElement();
                w.Close();
                MessageBox.Show("Configuración actualizada satisfactoriamente !", "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                Application.Restart();
            }
        }

        private void frmConfiguracion_Load(object sender, EventArgs e)
        {
            recuperar_configuracion();
        }

        private void recuperar_configuracion()
        {

            try //Si el archivo *.xml no existe
            {
                try
                {
                    XmlReader r = XmlReader.Create("Config_coopcel.xml");
                    r.ReadStartElement("CCL_Config");                    
                    textBox_usuario_oracle.Text = r.ReadElementString();
                    textBox_contrasena_oracle.Text = Program.desencriptar(r.ReadElementString(),"Coops4f4Inform4tic4Oficin4Princi");
                    textBox_usuarioWs.Text = r.ReadElementString();
                    textBox_passWs.Text = Program.desencriptar(r.ReadElementString(),"Coops4f4Inform4tic4Oficin4Princi");
                    textBox_service_name.Text = r.ReadElementString();                    
                    txtUrl.Text = r.ReadElementString();
                    txtPort.Text = r.ReadElementString();                    
                    r.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se encontró el archivo de configuración del Inteface de CoopCel: "+ ex.Message, "Aviso:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
