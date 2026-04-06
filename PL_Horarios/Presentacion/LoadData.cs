
using System;
using System.Data;
using System.Data.SqlClient;

namespace Presentacion
{
    public class LoadData
    {

        //private bool LoadDataTable(DataTable tbData)
        //{
        //    bool resultado = true;
        //    SqlConnection cn = new SqlConnection();

        //    cn = Conexion.getInstancia().CrearConexion();
        //    cn.Open();
        //    using (SqlBulkCopy s = new SqlBulkCopy(cn))
        //    {
        //        //ingresamos COLUMNAS ORIGEN HEADER EXCEL | COLUMNAS DESTINOS HEADER DATA BASE
        //        s.ColumnMappings.Add("Colaborador", "nombreColaborador");
        //        s.ColumnMappings.Add("CodigoColaborador", "codigoColaborador");
        //        s.ColumnMappings.Add("Sexo", "sexo");
        //        s.ColumnMappings.Add("CodigoRegional", "codigoRegional");
        //        s.ColumnMappings.Add("Periodo", "periodo");
        //        //s.ColumnMappings.Add("Fecha Escritura", "fechaEscritura");
        //        s.ColumnMappings.Add("HorasFeriado", "horasFeriado");
        //        s.ColumnMappings.Add("HorasRecargoNocturno", "horasRecargo_nocturno");
        //        s.ColumnMappings.Add("Faltas", "faltas");
        //        s.ColumnMappings.Add("Multas", "multas");
        //        s.ColumnMappings.Add("HorasExtrasMujeres", "horasExtrasMujeres");
        //        s.ColumnMappings.Add("HorasExtras", "horasExtras");
        //        s.ColumnMappings.Add("MinutosAtrasoAbandono", "minutosAtrasosAbandono");
        //        s.ColumnMappings.Add("MinutosAtrasoAbandonoEquivalenciaFaltas", "minutosAtrasosAbandonoEquivalenciaFaltas");
        //        s.ColumnMappings.Add("AplicaDescuentoAtrasos", "aplicaDescuentoAtrasos");
        //        s.ColumnMappings.Add("TiempoProgramado", "tiemproProgramado");
        //        s.ColumnMappings.Add("TiempoTrabajadoEfectivo", "tiempoTrabajadoEfectivo");

        //        //definimos la tabla a cargar
        //        s.DestinationTableName = "tbl_Colaborador";
        //        s.BulkCopyTimeout = 1500;
        //        try
        //        {
        //            s.WriteToServer(tbData);
        //        }
        //        catch (Exception e)
        //        {
        //            string st = e.Message;
        //            resultado = false;
        //        }
        //    }
            
        //    return resultado;
        //}

    }
}
