using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBase.Clases
{
    public class cPartidoCopa
    {
        public void Insertar(int IdCopa, int CodFace, int IdLocal,int IdVisitante,
            DateTime Fecha, int? Gl, int? Gv )
        {
            string sql = "insert into PartidoCopa ";
            sql = sql + "(IdCopa,CodFace,IdLocal,IdVisitante ";
            sql = sql + ",Fecha,Gl,Gv) ";
            sql = sql + " values ( ";
            sql = sql + IdCopa.ToString();
            sql = sql + "," + CodFace.ToString();
            sql = sql + "," + IdLocal.ToString();
            sql = sql + "," + IdVisitante.ToString();
            sql = sql + "," + "'" + Fecha + "'";
            if (Gl != null)
                sql = sql + "," + Gl.ToString();
            else
                sql = sql + ",null";

            if (Gv != null)
                sql = sql + "," + Gv.ToString();
            else
                sql = sql + ",null";

            sql = sql + ")";
            cDb.ExecutarNonQuery(sql);

        }
    }
}
