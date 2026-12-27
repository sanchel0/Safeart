using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class DigitoVerificadorBE
    {
        /*public DigitoVerificadorBE(string tableName, string dvh, string dvv)
        {
            TableName = tableName;
            DVH = dvh;
            DVV = dvv;
        }
        public string TableName { get; set; }
        public string DVH { get; set; }
        public string DVV { get; set; }*/
        public DigitoVerificadorBE(string tableName, string dvv, int cantidadRegistros)
        {
            TableName = tableName;
            DVV = dvv;
            CantidadRegistros = cantidadRegistros;
        }
        public string TableName { get; set; }
        public string DVV { get; set; }
        public int CantidadRegistros { get; set; }          // se obtiene contando los IDs
        public List<string> Registros { get; set; }         // null = el valor guardado fue alterado
    }
}
