namespace TreinoSaep2
{
    partial class F_GestaoEstoque
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvDados = new DataGridView();
            btnListar = new Button();
            txtIdProduto = new TextBox();
            cmbTipo = new ComboBox();
            mkdData = new MaskedTextBox();
            txtQuantidade = new TextBox();
            btnMovimentar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDados).BeginInit();
            SuspendLayout();
            // 
            // dgvDados
            // 
            dgvDados.AllowUserToAddRows = false;
            dgvDados.AllowUserToDeleteRows = false;
            dgvDados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDados.Dock = DockStyle.Bottom;
            dgvDados.Location = new Point(0, 300);
            dgvDados.Name = "dgvDados";
            dgvDados.ReadOnly = true;
            dgvDados.Size = new Size(800, 150);
            dgvDados.TabIndex = 0;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(697, 247);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(75, 23);
            btnListar.TabIndex = 1;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // txtIdProduto
            // 
            txtIdProduto.Location = new Point(124, 71);
            txtIdProduto.Name = "txtIdProduto";
            txtIdProduto.PlaceholderText = "Id do Produto";
            txtIdProduto.Size = new Size(100, 23);
            txtIdProduto.TabIndex = 2;
            txtIdProduto.TextChanged += txtIdProduto_TextChanged;
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Entrada", "Saída" });
            cmbTipo.Location = new Point(266, 71);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 3;
            // 
            // mkdData
            // 
            mkdData.Location = new Point(568, 71);
            mkdData.Mask = "0000/00/00";
            mkdData.Name = "mkdData";
            mkdData.Size = new Size(100, 23);
            mkdData.TabIndex = 4;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(427, 71);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.PlaceholderText = "Quantidade";
            txtQuantidade.Size = new Size(100, 23);
            txtQuantidade.TabIndex = 5;
            txtQuantidade.TextChanged += txtQuantidade_TextChanged;
            // 
            // btnMovimentar
            // 
            btnMovimentar.Location = new Point(685, 148);
            btnMovimentar.Name = "btnMovimentar";
            btnMovimentar.Size = new Size(87, 27);
            btnMovimentar.TabIndex = 6;
            btnMovimentar.Text = "Movimentar";
            btnMovimentar.UseVisualStyleBackColor = true;
            btnMovimentar.Click += btnMovimentar_Click;
            // 
            // F_GestaoEstoque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMovimentar);
            Controls.Add(txtQuantidade);
            Controls.Add(mkdData);
            Controls.Add(cmbTipo);
            Controls.Add(txtIdProduto);
            Controls.Add(btnListar);
            Controls.Add(dgvDados);
            Name = "F_GestaoEstoque";
            Text = "F_GestaoEstoque1";
            ((System.ComponentModel.ISupportInitialize)dgvDados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDados;
        private Button btnListar;
        private TextBox txtIdProduto;
        private ComboBox cmbTipo;
        private MaskedTextBox mkdData;
        private TextBox txtQuantidade;
        private Button btnMovimentar;
    }
}