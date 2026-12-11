namespace Burger_Point.UserControls
{
    partial class UcProdutoCard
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
            picProduto = new PictureBox();
            lblNome = new Label();
            lblDescricao = new Label();
            lblPreco = new Label();
            btnAdicionar = new Button();
            nudQuantidade = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)picProduto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).BeginInit();
            SuspendLayout();
            // 
            // picProduto
            // 
            picProduto.BackColor = Color.Transparent;
            picProduto.Location = new Point(14, 12);
            picProduto.Name = "picProduto";
            picProduto.Size = new Size(190, 100);
            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picProduto.TabIndex = 0;
            picProduto.TabStop = false;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(14, 125);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(135, 20);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome do produto";
            // 
            // lblDescricao
            // 
            lblDescricao.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescricao.Location = new Point(14, 155);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(190, 35);
            lblDescricao.TabIndex = 2;
            lblDescricao.Text = "Descrição";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.Location = new Point(14, 195);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(53, 21);
            lblPreco.TabIndex = 3;
            lblPreco.Text = "Preço";
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(85, 230);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(119, 32);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "ADICIONAR";
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // nudQuantidade
            // 
            nudQuantidade.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudQuantidade.Location = new Point(14, 230);
            nudQuantidade.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantidade.Name = "nudQuantidade";
            nudQuantidade.Size = new Size(57, 27);
            nudQuantidade.TabIndex = 5;
            nudQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // UcProdutoCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(nudQuantidade);
            Controls.Add(btnAdicionar);
            Controls.Add(lblPreco);
            Controls.Add(lblDescricao);
            Controls.Add(lblNome);
            Controls.Add(picProduto);
            Name = "UcProdutoCard";
            Size = new Size(218, 268);
            ((System.ComponentModel.ISupportInitialize)picProduto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picProduto;
        private Label lblNome;
        private Label lblDescricao;
        private Label lblPreco;
        private Button btnAdicionar;
        private NumericUpDown nudQuantidade;
    }
}
