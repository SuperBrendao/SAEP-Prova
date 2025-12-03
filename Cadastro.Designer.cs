namespace Gestao
{
    partial class Cadastro
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.DGV_Lista = new System.Windows.Forms.DataGridView();
            this.TB_nome = new System.Windows.Forms.TextBox();
            this.TB_Quantidade = new System.Windows.Forms.TextBox();
            this.TB_Peso = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.BTM_CAD = new System.Windows.Forms.Button();
            this.BTM_ATU = new System.Windows.Forms.Button();
            this.BTM_Deletar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Lista)).BeginInit();
            this.SuspendLayout();
            // 
            // DGV_Lista
            // 
            this.DGV_Lista.AllowUserToAddRows = false;
            this.DGV_Lista.AllowUserToDeleteRows = false;
            this.DGV_Lista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Lista.Location = new System.Drawing.Point(120, 63);
            this.DGV_Lista.Name = "DGV_Lista";
            this.DGV_Lista.ReadOnly = true;
            this.DGV_Lista.RowHeadersWidth = 62;
            this.DGV_Lista.RowTemplate.Height = 28;
            this.DGV_Lista.Size = new System.Drawing.Size(611, 172);
            this.DGV_Lista.TabIndex = 0;
            this.DGV_Lista.SelectionChanged += new System.EventHandler(this.DGV_Lista_SelectionChanged);
            // 
            // TB_nome
            // 
            this.TB_nome.Location = new System.Drawing.Point(145, 286);
            this.TB_nome.Name = "TB_nome";
            this.TB_nome.Size = new System.Drawing.Size(138, 26);
            this.TB_nome.TabIndex = 1;
            // 
            // TB_Quantidade
            // 
            this.TB_Quantidade.Location = new System.Drawing.Point(339, 286);
            this.TB_Quantidade.Name = "TB_Quantidade";
            this.TB_Quantidade.Size = new System.Drawing.Size(138, 26);
            this.TB_Quantidade.TabIndex = 2;
            // 
            // TB_Peso
            // 
            this.TB_Peso.Location = new System.Drawing.Point(569, 286);
            this.TB_Peso.Name = "TB_Peso";
            this.TB_Peso.Size = new System.Drawing.Size(138, 26);
            this.TB_Peso.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(149, 256);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nome";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(335, 263);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Quantidade";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(565, 256);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Peso";
            // 
            // BTM_CAD
            // 
            this.BTM_CAD.Location = new System.Drawing.Point(131, 333);
            this.BTM_CAD.Name = "BTM_CAD";
            this.BTM_CAD.Size = new System.Drawing.Size(93, 55);
            this.BTM_CAD.TabIndex = 9;
            this.BTM_CAD.Text = "Cadastra";
            this.BTM_CAD.UseVisualStyleBackColor = true;
            this.BTM_CAD.Click += new System.EventHandler(this.BTM_CAD_Click);
            // 
            // BTM_ATU
            // 
            this.BTM_ATU.Location = new System.Drawing.Point(363, 333);
            this.BTM_ATU.Name = "BTM_ATU";
            this.BTM_ATU.Size = new System.Drawing.Size(93, 55);
            this.BTM_ATU.TabIndex = 10;
            this.BTM_ATU.Text = "Atualizar";
            this.BTM_ATU.UseVisualStyleBackColor = true;
            this.BTM_ATU.Click += new System.EventHandler(this.BTM_ATU_Click);
            // 
            // BTM_Deletar
            // 
            this.BTM_Deletar.Location = new System.Drawing.Point(625, 333);
            this.BTM_Deletar.Name = "BTM_Deletar";
            this.BTM_Deletar.Size = new System.Drawing.Size(93, 55);
            this.BTM_Deletar.TabIndex = 11;
            this.BTM_Deletar.Text = "Deletar";
            this.BTM_Deletar.UseVisualStyleBackColor = true;
            this.BTM_Deletar.Click += new System.EventHandler(this.BTM_Deletar_Click);
            // 
            // Cadastro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.BTM_Deletar);
            this.Controls.Add(this.BTM_ATU);
            this.Controls.Add(this.BTM_CAD);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TB_Peso);
            this.Controls.Add(this.TB_Quantidade);
            this.Controls.Add(this.TB_nome);
            this.Controls.Add(this.DGV_Lista);
            this.Name = "Cadastro";
            this.Size = new System.Drawing.Size(822, 506);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Lista)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGV_Lista;
        private System.Windows.Forms.TextBox TB_nome;
        private System.Windows.Forms.TextBox TB_Quantidade;
        private System.Windows.Forms.TextBox TB_Peso;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BTM_CAD;
        private System.Windows.Forms.Button BTM_ATU;
        private System.Windows.Forms.Button BTM_Deletar;
    }
}
