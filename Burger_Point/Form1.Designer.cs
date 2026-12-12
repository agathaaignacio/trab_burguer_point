namespace Burger_Point
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            lblTitulo = new Label();
            flpProdutos = new FlowLayoutPanel();
            lstPedido = new ListBox();
            lblTotal = new Label();
            btnConfirmarPedido = new Button();
            pnlCabecalho = new Panel();
            lblTotemAtendimento = new Label();
            pnlLogo = new Panel();
            pictureBox1 = new PictureBox();
            pnlCardapioProdutos = new Panel();
            lblDescricaoProdutos = new Label();
            lblTituloProdutos = new Label();
            pnlCarrinho = new Panel();
            nudAlterarQuantidade = new NumericUpDown();
            btnAlterarQuantidade = new Button();
            btnLimparPedido = new Button();
            btnExcluirItem = new Button();
            lblCarrinho = new Label();
            pnlCabecalho.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlCardapioProdutos.SuspendLayout();
            pnlCarrinho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAlterarQuantidade).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(75, 17);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(172, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "BURGER POINT";
            // 
            // flpProdutos
            // 
            flpProdutos.AutoScroll = true;
            flpProdutos.BackColor = Color.White;
            flpProdutos.Location = new Point(10, 100);
            flpProdutos.Name = "flpProdutos";
            flpProdutos.Size = new Size(720, 400);
            flpProdutos.TabIndex = 2;
            // 
            // lstPedido
            // 
            lstPedido.BackColor = Color.White;
            lstPedido.BorderStyle = BorderStyle.None;
            lstPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstPedido.ForeColor = Color.FromArgb(45, 45, 45);
            lstPedido.FormattingEnabled = true;
            lstPedido.IntegralHeight = false;
            lstPedido.Location = new Point(15, 52);
            lstPedido.Name = "lstPedido";
            lstPedido.Size = new Size(285, 286);
            lstPedido.TabIndex = 4;
            lstPedido.SelectedIndexChanged += lstPedido_SelectedIndexChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(23, 32, 51);
            lblTotal.Location = new Point(15, 341);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(144, 25);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "TOTAL: R$ 0,00";
            // 
            // btnConfirmarPedido
            // 
            btnConfirmarPedido.BackColor = Color.FromArgb(27, 118, 80);
            btnConfirmarPedido.Cursor = Cursors.Hand;
            btnConfirmarPedido.FlatAppearance.BorderSize = 0;
            btnConfirmarPedido.FlatStyle = FlatStyle.Flat;
            btnConfirmarPedido.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfirmarPedido.ForeColor = Color.White;
            btnConfirmarPedido.Location = new Point(15, 506);
            btnConfirmarPedido.Name = "btnConfirmarPedido";
            btnConfirmarPedido.Size = new Size(280, 52);
            btnConfirmarPedido.TabIndex = 6;
            btnConfirmarPedido.Text = "CONFIRMAR PEDIDO";
            btnConfirmarPedido.UseVisualStyleBackColor = false;
            btnConfirmarPedido.Click += btnConfirmarPedido_Click;
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.BackColor = Color.FromArgb(23, 32, 51);
            pnlCabecalho.Controls.Add(lblTotemAtendimento);
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Dock = DockStyle.Top;
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(1084, 80);
            pnlCabecalho.TabIndex = 8;
            // 
            // lblTotemAtendimento
            // 
            lblTotemAtendimento.AutoSize = true;
            lblTotemAtendimento.BackColor = Color.Transparent;
            lblTotemAtendimento.ForeColor = Color.FromArgb(203, 214, 230);
            lblTotemAtendimento.Location = new Point(77, 45);
            lblTotemAtendimento.Name = "lblTotemAtendimento";
            lblTotemAtendimento.Size = new Size(151, 15);
            lblTotemAtendimento.TabIndex = 9;
            lblTotemAtendimento.Text = "Totem de autoatendimento";
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = Color.FromArgb(245, 181, 68);
            pnlLogo.Controls.Add(pictureBox1);
            pnlLogo.Location = new Point(19, 19);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(42, 42);
            pnlLogo.TabIndex = 9;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 42);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // pnlCardapioProdutos
            // 
            pnlCardapioProdutos.Controls.Add(lblDescricaoProdutos);
            pnlCardapioProdutos.Controls.Add(lblTituloProdutos);
            pnlCardapioProdutos.Controls.Add(flpProdutos);
            pnlCardapioProdutos.Location = new Point(18, 98);
            pnlCardapioProdutos.Name = "pnlCardapioProdutos";
            pnlCardapioProdutos.Size = new Size(740, 575);
            pnlCardapioProdutos.TabIndex = 10;
            // 
            // lblDescricaoProdutos
            // 
            lblDescricaoProdutos.AutoSize = true;
            lblDescricaoProdutos.ForeColor = Color.FromArgb(101, 113, 135);
            lblDescricaoProdutos.Location = new Point(18, 43);
            lblDescricaoProdutos.Name = "lblDescricaoProdutos";
            lblDescricaoProdutos.Size = new Size(301, 15);
            lblDescricaoProdutos.TabIndex = 11;
            lblDescricaoProdutos.Text = "Selecione os produtos e informe a quantidade desejada.";
            // 
            // lblTituloProdutos
            // 
            lblTituloProdutos.AutoSize = true;
            lblTituloProdutos.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloProdutos.Location = new Point(18, 12);
            lblTituloProdutos.Name = "lblTituloProdutos";
            lblTituloProdutos.Size = new Size(192, 30);
            lblTituloProdutos.TabIndex = 11;
            lblTituloProdutos.Text = "Monte seu pedido";
            // 
            // pnlCarrinho
            // 
            pnlCarrinho.BackColor = SystemColors.InactiveBorder;
            pnlCarrinho.Controls.Add(nudAlterarQuantidade);
            pnlCarrinho.Controls.Add(btnAlterarQuantidade);
            pnlCarrinho.Controls.Add(btnLimparPedido);
            pnlCarrinho.Controls.Add(btnExcluirItem);
            pnlCarrinho.Controls.Add(lblCarrinho);
            pnlCarrinho.Controls.Add(lstPedido);
            pnlCarrinho.Controls.Add(lblTotal);
            pnlCarrinho.Controls.Add(btnConfirmarPedido);
            pnlCarrinho.Location = new Point(772, 98);
            pnlCarrinho.Name = "pnlCarrinho";
            pnlCarrinho.Size = new Size(310, 575);
            pnlCarrinho.TabIndex = 11;
            // 
            // nudAlterarQuantidade
            // 
            nudAlterarQuantidade.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudAlterarQuantidade.Location = new Point(52, 407);
            nudAlterarQuantidade.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudAlterarQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAlterarQuantidade.Name = "nudAlterarQuantidade";
            nudAlterarQuantidade.Size = new Size(57, 29);
            nudAlterarQuantidade.TabIndex = 12;
            nudAlterarQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAlterarQuantidade
            // 
            btnAlterarQuantidade.BackColor = Color.Navy;
            btnAlterarQuantidade.Cursor = Cursors.Hand;
            btnAlterarQuantidade.FlatAppearance.BorderSize = 0;
            btnAlterarQuantidade.FlatStyle = FlatStyle.Flat;
            btnAlterarQuantidade.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlterarQuantidade.ForeColor = Color.White;
            btnAlterarQuantidade.Location = new Point(122, 403);
            btnAlterarQuantidade.Name = "btnAlterarQuantidade";
            btnAlterarQuantidade.Size = new Size(167, 35);
            btnAlterarQuantidade.TabIndex = 14;
            btnAlterarQuantidade.Text = "ALTERAR QUANTIDADE";
            btnAlterarQuantidade.UseVisualStyleBackColor = false;
            btnAlterarQuantidade.Click += btnAlterarQuantidade_Click;
            // 
            // btnLimparPedido
            // 
            btnLimparPedido.BackColor = SystemColors.ControlDarkDark;
            btnLimparPedido.Cursor = Cursors.Hand;
            btnLimparPedido.FlatAppearance.BorderSize = 0;
            btnLimparPedido.FlatStyle = FlatStyle.Flat;
            btnLimparPedido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimparPedido.ForeColor = Color.White;
            btnLimparPedido.Location = new Point(163, 460);
            btnLimparPedido.Name = "btnLimparPedido";
            btnLimparPedido.Size = new Size(126, 26);
            btnLimparPedido.TabIndex = 13;
            btnLimparPedido.Text = "LIMPAR PEDIDO";
            btnLimparPedido.UseVisualStyleBackColor = false;
            btnLimparPedido.Click += btnLimparPedido_Click;
            // 
            // btnExcluirItem
            // 
            btnExcluirItem.BackColor = Color.Firebrick;
            btnExcluirItem.Cursor = Cursors.Hand;
            btnExcluirItem.FlatAppearance.BorderSize = 0;
            btnExcluirItem.FlatStyle = FlatStyle.Flat;
            btnExcluirItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluirItem.ForeColor = Color.White;
            btnExcluirItem.Location = new Point(13, 460);
            btnExcluirItem.Name = "btnExcluirItem";
            btnExcluirItem.Size = new Size(144, 26);
            btnExcluirItem.TabIndex = 6;
            btnExcluirItem.Text = "CANCELAR PEDIDO";
            btnExcluirItem.UseVisualStyleBackColor = false;
            btnExcluirItem.Click += btnCancelarPedido_Click;
            // 
            // lblCarrinho
            // 
            lblCarrinho.AutoSize = true;
            lblCarrinho.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCarrinho.Location = new Point(15, 15);
            lblCarrinho.Name = "lblCarrinho";
            lblCarrinho.Size = new Size(113, 25);
            lblCarrinho.TabIndex = 12;
            lblCarrinho.Text = "Seu pedido";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 245, 248);
            ClientSize = new Size(1084, 685);
            Controls.Add(pnlCarrinho);
            Controls.Add(pnlCardapioProdutos);
            Controls.Add(pnlLogo);
            Controls.Add(pnlCabecalho);
            ForeColor = Color.FromArgb(23, 32, 51);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BURGER POINT - Totem de Autoatendimento";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlCardapioProdutos.ResumeLayout(false);
            pnlCardapioProdutos.PerformLayout();
            pnlCarrinho.ResumeLayout(false);
            pnlCarrinho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAlterarQuantidade).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private FlowLayoutPanel flpProdutos;
        private ListBox lstPedido;
        private Label lblTotal;
        private Button btnConfirmarPedido;
        private Panel pnlCabecalho;
        private Label lblTotemAtendimento;
        private Panel pnlLogo;
        private PictureBox pictureBox1;
        private Panel pnlCardapioProdutos;
        private Label lblDescricaoProdutos;
        private Label lblTituloProdutos;
        private Panel pnlCarrinho;
        private Label lblCarrinho;
        private Button btnExcluirItem;
        private Button btnLimparPedido;
        private Button btnAlterarQuantidade;
        private NumericUpDown nudAlterarQuantidade;
    }
}
