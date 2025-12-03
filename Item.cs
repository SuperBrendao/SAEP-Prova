using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Banco;
using MySql.Data.MySqlClient;

namespace Gestao
{
    internal class Item: BancoDeDados
    {

        public int id{ get; private set; }
        public string Nome{get;private set;}
        public int Quantidada {get;private set;}
        public int Peso {get;private set;}
        public DateTime? validade {get;private set;}

        private string _NomeTabela="item";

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
                        Nome = reader.GetString("nome");
                        Quantidada = reader.GetInt16("Quantidade");
                        validade = reader.GetDateTime("Validade");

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
