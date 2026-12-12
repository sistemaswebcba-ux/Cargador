using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace ProyectoBase.Clases
{
    public class cCopa
    {
        public DataTable GetCopas(int Finalizado)
        {
            string sql = "select * from Copa ";
            if (Finalizado ==1)
                sql = sql + "where Finalizado ==1 ";
            sql = sql + " order by Nombre ";
            return cDb.ExecuteDataTable(sql);
        }
    }
}
