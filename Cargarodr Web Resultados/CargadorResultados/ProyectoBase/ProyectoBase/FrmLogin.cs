using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoBase
{
    public partial class FrmLogin : FrmBase
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text =="PABLO" && txtClave.Text =="332211" )
            {
                Principal Frm = new Principal();
                Frm.Show();
            }
            else
            {
                MessageBox.Show("Usuario incorrecto");
            }
        }
    }
}
