using System.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace Banco
{
    public class BancoDeDados
    {

        private string server = "localhost";
        private string database = "Gestao";
        private string username = "root";
        private string password = "";
        // 
        //
        private string comando;
        public BancoDeDados()
        {
            comando = $"server={server};database={database};uid={username};pwd={password};";
        }
        //
        //
        //
        public virtual string VerificarExistenciaRegistros(string tabela, string condicao = "")
        {
            string comandoSQL = (condicao != "")
             ? $"SELECT * FROM {tabela} WHERE {condicao};"
             : $"SELECT * FROM {tabela};";
            //MessageBox.Show(comandoSQL);
            return comandoSQL;
        }
        //
        public string RetornarSelect(string tabela, string condicao = "")
        {
            string comandoSQL = (condicao != "")
             ? $"SELECT * FROM {tabela} WHERE {condicao};"
             : $"SELECT * FROM {tabela};";
            return comandoSQL;
        }
        //
        //
        //
        public virtual bool AdicionarRegistro(string tabela, string campos = "", string valores = "")
        {
            string comandoSQL = $"INSERT INTO {tabela} ({campos}) VALUES ({valores});";
            return ExecultarComando(comandoSQL);
        }
        //
        //
        //
        public virtual bool AtualizarRegistro(string tabela, string setValores = "", string condicao = "")
        {
            string comandoSQL = $"UPDATE {tabela} SET {setValores} WHERE {condicao};";
            return ExecultarComando(comandoSQL);
        }
        //  
        //  
        //
        public virtual bool DeletarRegistro(string tabela, string condicao = "")
        {
            string comandoSQL = $"DELETE FROM {tabela} WHERE {condicao};";
            return ExecultarComando(comandoSQL);
        }
        //  
        //  
        //
        public virtual bool BuscarRegistrosDoBanco(string tabela = "", string condicao = "") { return false; }
        //  
        //  
        //    
        public MySqlConnection Conectar()
        {
            var conexao = new MySqlConnection(comando);
            conexao.Open();
            return conexao;
        }

        public MySqlDataReader RetornarDataRead(string comandoSQL)
        {
            var conexao = Conectar();
            var cmd = new MySqlCommand(comandoSQL, conexao);
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }
        //  
        //  
        //
        private bool ExecultarComando(string comandoSQL)
        {
            // System.Console.WriteLine(comandoSQL);  //debug
            //MessageBox.Show(comandoSQL);
            try
            {
                using (MySqlConnection conexao = new BancoDeDados().Conectar())
                {
                    using (MySqlCommand comando = new MySqlCommand(comandoSQL, conexao))
                    {
                        comando.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        //  
        //  
        //

        public virtual int RetornarNumeroDeRegistrosPorTabela(string tabela = "", string condicao = "")
        {
            try
            {
                string codigoSQL = (condicao == "")
                    ? $"SELECT COUNT(*)from {tabela};"
                    : $"SELECT COUNT(*)from {tabela} WHERE {condicao}";

                using (var dataReader = RetornarDataRead(codigoSQL))
                {
                    if (dataReader.Read()) return dataReader.GetInt32("COUNT(*)");
                    return 0;
                }
            }
            catch
            {
                return -1;
            }
        }

        public static MySqlCommand RetornarComando(string comandoSQL)
        {
            MySqlConnection conexao = new BancoDeDados().Conectar();
            MySqlCommand cmd = new MySqlCommand(comandoSQL, conexao);
            return cmd;
        }
    }
}