namespace Gestao
{
    partial class Estoque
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
            this.DGV_Estoque = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Estoque)).BeginInit();
            this.SuspendLayout();
            // 
            // DGV_Estoque
            // 
            this.DGV_Estoque.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGV_Estoque.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DGV_Estoque.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Estoque.Location = new System.Drawing.Point(84, 72);
            this.DGV_Estoque.Name = "DGV_Estoque";
            this.DGV_Estoque.RowHeadersWidth = 62;
            this.DGV_Estoque.RowTemplate.Height = 28;
            this.DGV_Estoque.Size = new System.Drawing.Size(656, 386);
            this.DGV_Estoque.TabIndex = 0;
            // 
            // Estoque
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.DGV_Estoque);
            this.Name = "Estoque";
            this.Size = new System.Drawing.Size(822, 506);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Estoque)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGV_Estoque;
    }
}
