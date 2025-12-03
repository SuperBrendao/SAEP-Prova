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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Label.Text = User.nome;
        }

       static public bool voltar;

        private void historicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1.Visible = false;
            label1.Visible = false;
            Label.Visible = false;
            CriarNotaTela(new Modi());
           
        }

        private void cadastrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1.Visible = false;
            label1.Visible = false;
            Label.Visible = false;
            CriarNotaTela(new Cadastro());
           
        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1.Visible = false;
            label1.Visible = false;
            Label.Visible = false;
            CriarNotaTela(new Estoque());
           
        }

        private void CriarNotaTela(Control Tela)
        {
            RemoverCosoleUser();
            ChamarConsoleUser(Tela);
        }

        private void ChamarConsoleUser(Control Tela)
        {
            Controls.Add(Tela);
            Tela.Dock = DockStyle.Fill;
        }


        private void RemoverCosoleUser()
        {
            foreach (Control control in this.Controls.OfType<UserControl>().ToList())
            {
                if (control is UserControl userControl)
                {
                    this.Controls.Remove(userControl);
                    userControl.Dispose();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            voltar=true;
            this.Close();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1.Visible = true;
            label1.Visible = true;
            Label.Visible = true;
            RemoverCosoleUser();
           
        }


        
    }
}
