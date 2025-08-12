using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PJgestion_Empleados.datos
{
     public class d_empleados1
    {
        public DataTable listar_empleados(string cbusqueda){
            SqlDataReader resultado;
            DataTable tabla = new DataTable();
            Sqlconnection sqlcon= new Sqlconnection();

            try
            {
                sqlcon = conexion.crearintancia().crearconexion();
                sqlcommand comando = new sqlcommand("sp_listar_empleados",sqlcon);
                comando.CommandType = CommandType.StoredProcedure;

                comando.parameters.add("@cbusqueda",SqlDbType.VarChar).value = cbusqueda;
                sqlcon.open();
                resultado = comando.ExecuteReader();
                tabla.Load(resultado);
                return tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }
             finally
            {
                if (sqlcon.state == ConnectionState.Open) {
                    sqlcon.close();
            }

        }




    }
}
