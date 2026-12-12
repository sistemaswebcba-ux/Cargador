using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoBase.Clases;

namespace ProyectoBase
{
    public partial class FrmPartidoCopa : FrmBase
    {
        public FrmPartidoCopa()
        {
            InitializeComponent();
        }

        private void FrmPartidoCopa_Load(object sender, EventArgs e)
        {
            cFunciones fun = new Clases.cFunciones();
            cCopa copa = new Clases.cCopa();
            DataTable tbCopa = copa.GetCopas(0);
            fun.LlenarComboDatatable (cmbCopa, tbCopa, "Nombre" ,"IdCopa" );
            DataTable tbFace = cDb.ExecuteDataTable("select * from Face ");
            fun.LlenarComboDatatable(cmbFace, tbFace, "Nombre", "CodFace");
           
        }

        private void btnBuscarLocal_Click(object sender, EventArgs e)
        {
            cFunciones fun = new cFunciones();
            string Nombre = "";
            if (txtLocal.Text != "")
                Nombre = txtLocal.Text;
            cEquipo equipo = new Clases.cEquipo();
            DataTable tbLocal = equipo.GetAllEquipos(Nombre);
            fun.LlenarComboDatatable(cmbLocal, tbLocal, "Equipo", "IdEquipo");
        }

        private void btnBuscarVisitante_Click(object sender, EventArgs e)
        {   
            cFunciones fun = new Clases.cFunciones();
            cEquipo equipo = new Clases.cEquipo();
            string Nombre = "";
            if (txtVisitante.Text != "")
                Nombre = txtVisitante.Text;
            DataTable tbVisitante = equipo.GetAllEquipos(Nombre);
            fun.LlenarComboDatatable(cmbVisitante, tbVisitante, "Equipo", "IdEquipo");
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (Validar ()==true)
            {
                MessageBox.Show("graba"); 
            }
        }

        private Boolean Validar()
        {
            Boolean Op = true;
                  
            if (cmbCopa.SelectedIndex < 1)
            {
                MessageBox.Show("Debe seleccionar unacopa ");
                return false;
            }

            if (cmbFace.SelectedIndex < 1)
            {
                MessageBox.Show("Debe seleccionar una face ");
                return false;
            }
            if (cmbLocal.SelectedIndex < 1)
            {
                MessageBox.Show("Debe seleccionar un local ");
                return false; 
            }
             
            if (cmbVisitante.SelectedIndex < 1)
            {
                MessageBox.Show("Debe seleccionar un visitante ");
                return false;
            }

            if (chkRegistrarGoles.Checked ==true)
            {
                if (txtGolLocal.Text =="")
                {
                    MessageBox.Show("Debe ingresar goles del local");
                    return false;
                }
                 
                if (txtGolVisitante.Text == "")
                {
                    MessageBox.Show("Debe ingresar goles del visitante");
                    return false;
                }
            }


            return Op;
        }
    }
}
