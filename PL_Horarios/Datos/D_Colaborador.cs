using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;
using Entidades.Logs;

namespace Datos
{
    public class D_Colaborador
    {
        public DataTable Listado_Colaborador(string cTexto)
        {
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection SQLCon = new SqlConnection();
            try
            {
                SQLCon = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("SP_NoMarcan_Listado", SQLCon);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@cTexto", SqlDbType.VarChar).Value = cTexto;
                SQLCon.Open();
                Resultado = Comando.ExecuteReader();
                Tabla.Load(Resultado);
                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQLCon.State == ConnectionState.Open) SQLCon.Close();
            }
        }

        public DataTable BuscarTop1_Colaborador(string cTexto)
        {
            SqlDataAdapter Resultado;
            DataTable Tabla = new DataTable();
            SqlConnection SQLCon = new SqlConnection();
            try
            {
                SQLCon = Conexion.getInstancia().CrearConexion();
                SQLCon.Open();
                Resultado = new SqlDataAdapter(cTexto, SQLCon);
                Resultado.Fill(Tabla);
                return Tabla;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQLCon.State == ConnectionState.Open) SQLCon.Close();
            }
        }


        public string Guardar_Colaborador(Personal oPer)
        {
            string Rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon = Conexion.getInstancia().CrearConexion();
                SqlCommand Comando = new SqlCommand("SP_Colaborador_Guardar", SqlCon);
                Comando.CommandType = CommandType.StoredProcedure;
                Comando.Parameters.Add("@nOpcion", SqlDbType.Int).Value = 1;
                Comando.Parameters.Add("@cPeriodo", SqlDbType.Date).Value = oPer.Periodo;
                Comando.Parameters.Add("@cNombreColaborador", SqlDbType.VarChar).Value = oPer.Colaborador;
                Comando.Parameters.Add("@cCodigoColaborador", SqlDbType.VarChar).Value = oPer.CodigoColaborador;
                Comando.Parameters.Add("@cSexo", SqlDbType.Char).Value = oPer.Sexo;
                Comando.Parameters.Add("@cCodigoRegional", SqlDbType.VarChar).Value = oPer.CodigoRegional;
                Comando.Parameters.Add("@cComentario", SqlDbType.VarChar).Value = oPer.Comentario;
                Comando.Parameters.Add("@cEstado", SqlDbType.Char).Value = oPer.Estado;
                Comando.Parameters.Add("@cMensaje", SqlDbType.VarChar).Value = oPer.Mensaje;
                Comando.Parameters.Add("@cHorasFeriado", SqlDbType.Decimal).Value = oPer.HorasFeriado;
                Comando.Parameters.Add("@cHorasRecargoNocturno", SqlDbType.Decimal).Value = oPer.HorasRecargoNocturno;
                Comando.Parameters.Add("@cFaltas", SqlDbType.Decimal).Value = oPer.Faltas;
                Comando.Parameters.Add("@cMultas", SqlDbType.Decimal).Value = oPer.Multas;
                Comando.Parameters.Add("@cHorasExtrasMujer", SqlDbType.Decimal).Value = oPer.HorasExtrasMujeres;
                Comando.Parameters.Add("@cHorasExtras", SqlDbType.Decimal).Value = oPer.HorasExtras;
                Comando.Parameters.Add("@cMinutosAtrasasos", SqlDbType.Decimal).Value = oPer.MinutosAtraso;
                Comando.Parameters.Add("@cMinutosAbandono", SqlDbType.Decimal).Value = oPer.MinutosAbandono;
                Comando.Parameters.Add("@cMinutosAtrasasosAbandonoEquiFaltas", SqlDbType.Decimal).Value = oPer.MinutosAtrasoAbandonoEquivalenciaFaltas;
                Comando.Parameters.Add("@cAplicaDescuentosAtrasos", SqlDbType.Char).Value = oPer.AplicaDescuentoAtrasos;
                Comando.Parameters.Add("@cTiempoProgramado", SqlDbType.Decimal).Value = oPer.TiempoProgramado;
                Comando.Parameters.Add("@cTiempoTrabajadoEfectivo", SqlDbType.Decimal).Value = oPer.TiempoTrabajadoEfectivo;
                Comando.Parameters.Add("@cTiempoDiasTrabajado", SqlDbType.Decimal).Value = oPer.TiempoDiasTrabajado;
                Comando.Parameters.Add("@cCodigoUsuario", SqlDbType.Int).Value = 1;
                SqlCon.Open();
                Rpta = Comando.ExecuteNonQuery() >= 1 ? "OK" : "No se pudo registrar los datos";
            }
            catch (Exception ex)
            {
                Rpta = ex.Message;
                Logger.Logs(Logger.error, Rpta);
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open)
                    SqlCon.Close();
            }
            return Rpta;
        }
    }
}
