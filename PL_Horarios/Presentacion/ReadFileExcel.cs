using System;
using System.Collections.Generic;
using System.Globalization;

namespace Presentacion
{
    public class ReadFileExcel
    {
        public NumberFormatInfo format;
        //creamos el diccionario de fecha
        public Dictionary<string, string> months;
        public ReadFileExcel()
        {
            try
            {
                format = new NumberFormatInfo();
                format.NegativeSign = "-";
                format.NumberDecimalSeparator = ".";
                format.PerMilleSymbol = ",";
                months = new Dictionary<string, string>()
                {
                    { "JAN", "01"},
                    { "FEB", "02"},
                    { "MAR", "03"},
                    { "APR", "04"},
                    { "MAY", "05"},
                    { "JUN", "06"},
                    { "JUL", "07"},
                    { "AUG", "08"},
                    { "SEP", "09"},
                    { "OCT", "10"},
                    { "NOV", "11"},
                    { "DEC", "12"},
                };
            }
            catch (Exception ex)
            {
                throw ex;
                // escribirMensajeVisor("Error al crear el objeto de Datos " + ex.Message, "1");
            }
        }


        public void InsertarColaborador(string path)
        { 

        }


    }
}
