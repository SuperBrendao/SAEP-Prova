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
    public partial class Estoque : UserControl
    {
        public Estoque()
        {
            InitializeComponent();
            BuscarPorItem();
        }



        private void BuscarPorItem()

        {
            using (MySqlConnection conexao = new BancoDeDados().Conectar())
            {

                string ComandoSQL = "SELECT q.Quantidade as 'Q.Min', i.Nome, i.Quantidade as 'Q.atual' ,i.Peso, i.Validade FROM item as i JOIN estoque as Q ON i.ID_estoque=q.id;";
                MySqlDataAdapter MostarLista = new MySqlDataAdapter(ComandoSQL, conexao);

                var tabella = new DataTable();
                MostarLista.Fill(tabella);
                DGV_Estoque.DataSource = tabella;

            }
        }

        private void DGV_ListaFornecedor_SelectionChanged(object sender, EventArgs e)
        {
            if (DGV_Estoque.SelectedRows.Count > 0)
            {
                DataGridViewRow linhaSelecionada = DGV_Estoque.SelectedRows[0];
                GuardarDadosDaLinha(linhaSelecionada);
            }
        }

        public void GuardarDadosDaLinha(DataGridViewRow linha)
        {
            try
            {
                DataGridViewRow linhaSelecionada = DGV_Estoque.SelectedRows[0];

               // TB_NomeFornecedor.Text = linhaSelecionada.Cells[0].Value.ToString();
               // TB_CNPJ.Text = linhaSelecionada.Cells[1].Value.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados da linha: " + ex.Message);
            }
        }
    }
}
