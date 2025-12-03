using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Banco;

namespace Gestao
{
    public class User:BancoDeDados
    {
        static public int Id { get; private set; } 
        public static string nome { get; private set; }
        

        public override bool AdicionarRegistro(string tabela="User", string campos = "", string valores = "")
        {
            return base.AdicionarRegistro(tabela, campos, valores);
        }

        public override bool AtualizarRegistro(string tabela="User", string setValores = "", string condicao = "")
        {
            return base.AtualizarRegistro(tabela, setValores, condicao);
        }

        public override bool DeletarRegistro(string tabela="user", string condicao = "")
        {
            return base.DeletarRegistro(tabela, condicao);
        }


        public override bool BuscarRegistrosDoBanco(string tabela = "", string condicao = "")
        {
            string comandoSQL = RetornarSelect("user", condicao);
            try
            {
                using (var reader = RetornarDataRead(comandoSQL))
                {
                    if (reader == null) return false;

                  

                    if (reader.Read())
                    {
                        Id=reader.GetInt32("id");
                        nome=reader.GetString("Nome");
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception x)
            {
                //System.Windows.MessageBox.Show($"{x}");
                return false;
            }
        }

    }
}
