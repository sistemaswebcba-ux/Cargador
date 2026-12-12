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
    public partial class FrmProcesarFixture : Form
    {
        public FrmProcesarFixture()
        {
            InitializeComponent();
        }

        private void FrmProcesarFixture_Load(object sender, EventArgs e)
        {
            CargarTorneo();
        }

        private void CargarTorneo()
        {
            cFunciones fun = new Clases.cFunciones();
            cTorneo torneo = new cTorneo();
            DataTable trdo = torneo.GetTorneos();
            fun.LlenarComboDatatable(cmbTorneo, trdo, "Campeonato", "IdTorneo");

        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (cmbTorneo.SelectedIndex<1)
            {
                MessageBox.Show("Debe seleccionar un torneo ");
                return;
            }

            int IdTorneoNuevo = 5;

            int IdTorneo = Convert.ToInt32(cmbTorneo.SelectedValue);
            string sql = "select * from Fixture where IdTorneo=" + IdTorneo.ToString();
            DataTable trdo = cDb.ExecuteDataTable(sql);
            int Fecha = 0;
            int IdLocal = 0,IdVisitante = 0;
            int can = 0;
            for (int i = 0; i < trdo.Rows.Count ; i++)
            {
                Fecha = Convert.ToInt32(trdo.Rows[i]["Fecha"]);
                IdLocal = Convert.ToInt32(trdo.Rows[i]["IdLocal"]);
                IdVisitante = Convert.ToInt32(trdo.Rows[i]["IdVisitante"]);
                //grabo las fechas curzadas
                sql = "insert into Fixture (IdTorneo, Fecha,IdLocal,IdVisitante)";
                sql = sql + " values (" + IdTorneoNuevo.ToString();
                sql = sql + "," + Fecha.ToString();
                sql = sql + "," + IdVisitante.ToString();
                sql = sql + "," + IdLocal.ToString();
                sql = sql + ")";
             //   cDb.ExecutarNonQuery(sql);
                can = can + 1;
            }

            MessageBox.Show("Registros insertados" + can.ToString());
           
        }
    }
}
