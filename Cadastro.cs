using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banco;
using MySql.Data.MySqlClient;

namespace Gestao
{
    public partial class Cadastro : UserControl
    {
        public Cadastro()
        {
            InitializeComponent();
            BuscarPorItem();

        }

        DateTime dataParaInserir = DateTime.Now;


        private int id;

        private void BuscarPorItem()

        {
            using (MySqlConnection conexao = new BancoDeDados().Conectar())
            {

                string ComandoSQL = "SELECT NOME, QUANTIDADE, PESO, VALIDADE FROM ITEM;";
                MySqlDataAdapter MostarLista = new MySqlDataAdapter(ComandoSQL, conexao);

                var tabella = new DataTable();
                MostarLista.Fill(tabella);
                DGV_Lista.DataSource = tabella;

            }
        }

        private void DGV_Lista_SelectionChanged(object sender, EventArgs e)
        {
            if (DGV_Lista.SelectedRows.Count > 0)
            {
                DataGridViewRow linhaSelecionada = DGV_Lista.SelectedRows[0];
                GuardarDadosDaLinha(linhaSelecionada);
            }

        }

        public void GuardarDadosDaLinha(DataGridViewRow linha)
        {
            try
            {
                DataGridViewRow linhaSelecionada = DGV_Lista.SelectedRows[0];

                TB_nome.Text = linhaSelecionada.Cells["Nome"].Value.ToString();
                TB_Quantidade.Text = linhaSelecionada.Cells["Quantidade"].Value.ToString();
                TB_Peso.Text = linhaSelecionada.Cells["Peso"].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados da linha: " + ex.Message);
            }
        }

        private void BTM_CAD_Click(object sender, EventArgs e)
        {
            if (verificar()) 
            {
                Item item = new Item();
                if (item.AdicionarRegistro(campos: "id_Estoque,nome,Quantidade,Peso,Validade",
                      valores: $"'1','{TB_nome.Text}','{Convert.ToInt16(TB_Quantidade.Text)}','{Convert.ToInt16(TB_Peso.Text)}','2028-02-10'"))

                {
                    MessageBox.Show("Cadastro feito com sucesso");
                    mod("Cadastro");
                }
                else 
                {
                    MessageBox.Show("Nao foi possivel fazer o cadastro");
                }
                     
            }
            else { Mensagem(); }
            BuscarPorItem();
        }

        private void BTM_ATU_Click(object sender, EventArgs e)
        {

            if (verificar()) 
            {


                DialogResult resultado = MessageBox.Show(
                "Você tem certeza que deseja realizar esta ação?", 
                "Confirmação de Ação",                           
                MessageBoxButtons.YesNo,                        
                MessageBoxIcon.Question                           
                );

                // Verifica o resultado retornado pelo MessageBox 
                if (resultado == DialogResult.No)
                {
                    return;
                }

               Item item = new Item();
               item.BuscarRegistrosDoBanco(condicao:$"nome='{TB_nome.Text}'");
               
               bool i = (item.AtualizarRegistro(setValores:$"Nome='{TB_nome.Text}', Quantidade='{Convert.ToInt16(TB_Quantidade.Text)}',Peso='{Convert.ToInt16(TB_Peso.Text)}' ",condicao:$"ID='{item.id}'"));
               MessageBox.Show((i)?"Cadastro feito com sucesso":"nao foi possivel fazer o cadastro");
                mod("Atualização");
            }
            else { Mensagem(); }
            BuscarPorItem();

        }

        private void BTM_Deletar_Click(object sender, EventArgs e)
        {

            if (verificar()) 
            {
                DialogResult resultado = MessageBox.Show(
               "Você tem certeza que deseja realizar esta ação?",
               "Confirmação de Ação",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
               );

                // Verifica o resultado retornado pelo MessageBox 
                if (resultado == DialogResult.No)
                {
                    return;
                }
                Item item = new Item();

                item.BuscarRegistrosDoBanco(condicao: $"nome='{TB_nome.Text}'");
                bool i = item.DeletarRegistro(condicao:$"id='{item.id}'");
                MessageBox.Show((i) ? "Remoção feito com sucesso" : "nao foi possivel fazer a Remoção");
                mod("Remoção");
               
            }
            else { Mensagem(); }
            BuscarPorItem();
        }


        private bool verificar() 
        {
            return TB_nome.Text != "" && TB_Peso.Text != "" && TB_Quantidade.Text != "";
        }
        private void Mensagem() 
        {
            MessageBox.Show("Preencha todos os campos");
        }


        private void mod(string mod) 
        {
            Item item = new Item();
            Mode mode = new Mode();
            item.BuscarRegistrosDoBanco(condicao: $"Nome='{TB_nome.Text}'");
            string dataFormatada = dataParaInserir.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            mode.AdicionarRegistro(campos: "ID_Item,User_Mode,Data_Mode,tIPO", valores: $"'{item.id}','{User.nome}','2026-10-10','{mod}'");
        }

       
    }
}
