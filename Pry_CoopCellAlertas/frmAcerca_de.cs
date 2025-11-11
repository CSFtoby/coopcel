using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;

namespace Pry_CoopCellAlertas
{
    public partial class frmAcerca_de : Form
    {
        public frmAcerca_de()
        {
            InitializeComponent();
            labelProducName.Text = Application.ProductName;
           

        }

        private void frmAcerca_de_Load(object sender, EventArgs e)
        {
            string sultimos_cambios = @"
             - Se agrego el tipo de mensaje NUEVALAZOS, FET y TOKENFET
             - Se agrego pantalla de configurar y que al iniciar se lea y se tome esta informacion tanto para la conexion Oracle como con la url del WebServices


            Software Prerequisito :
 
             - Microsoft Framework 4.0 o superior
             - OracleDataAccess             

            ";

            txtObs.Text = sultimos_cambios;
            labelAsemblyVersion.Text = "Assembly Version : " + Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
