using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestao
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (TB_Nome.Text != "" && tb_s.Text != "")
            {
                User user = new User();
                if (user.BuscarRegistrosDoBanco(condicao: $"nome='{TB_Nome.Text}' AND senha = '{tb_s.Text}'"))
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else 
                {
                    MessageBox.Show("Usuario nao existe");
                }
            }
            else 
            {
                MessageBox.Show("Preencha todos os campos");
            }
        }
    }
}
