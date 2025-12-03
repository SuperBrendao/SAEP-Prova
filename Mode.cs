using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Banco;
using MySql.Data.MySqlClient;

namespace Gestao
{
    internal class Mode:BancoDeDados
    {

        public int id { get; private set; }
        public string Nome_User { get; private set; }
        public int id_Item { get; private set; }    
        public string Tipo { get; private set;   }


        private string _NomeTabela = "mode";

        public override string VerificarExistenciaRegistros(string tabela = "", string condicao = "")
        {
            return base.VerificarExistenciaRegistros(_NomeTabela, condicao);
        }
        //
        //
        public override bool AdicionarRegistro(string tabela = "", string campos = "", string valores = "")
        {
            return base.AdicionarRegistro(_NomeTabela, campos, valores);
        }
        //
        public override bool AtualizarRegistro(string tabela = "", string setValores = "", string condicao = "")
        {
            return base.AtualizarRegistro(_NomeTabela, setValores, condicao);
        }
        //
        public override bool DeletarRegistro(string tabela = "", string condicao = "")
        {
            return base.DeletarRegistro(_NomeTabela, condicao);
        }
        //
        //
        public override bool BuscarRegistrosDoBanco(string tabela = "", string condicao = "")
        {
            string comandoSQL = RetornarSelect(_NomeTabela, condicao);

            // System.Windows.Forms.MessageBox.Show(comandoSQL);
            try
            {

                using (MySqlDataReader reader = RetornarDataRead(comandoSQL))
                {
                    if (reader == null) return false;



                    if (reader.Read())
                    {
                        id = reader.GetInt16("ID");
                        id_Item = reader.GetInt16("ID_Item");
                        Nome_User = reader.GetString("User_Mod");
                        Tipo = reader.GetString("Tipo");
                        
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception x)
            {
                //System.Windows.Forms.MessageBox.Show($"{x}");
                return false;
            }
        }
    }
}
