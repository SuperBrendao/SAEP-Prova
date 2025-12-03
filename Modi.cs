using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banco;
using MySql.Data.MySqlClient;

namespace Gestao
{
    public partial class Modi : UserControl
    {
        public Modi()
        {

            InitializeComponent();
            BuscarPorItem();
        }
        private void BuscarPorItem()

        {
            using (MySqlConnection conexao = new BancoDeDados().Conectar())
            {

                string ComandoSQL = "SELECT i.Nome as produto, m.User_mode as Funcionario, m.data_Mode as 'Data Modificação', m.tipo FROM ITEM as i join Mode as m ON m.id_Item=i.id;";
                MySqlDataAdapter MostarLista = new MySqlDataAdapter(ComandoSQL, conexao);

                var tabella = new DataTable();
                MostarLista.Fill(tabella);
                dgv_Lista.DataSource = tabella;

            }
        }
    }
}
