namespace TreinoSaep2
{
    partial class F_CadProdutos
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
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            panel1 = new Panel();
            txtNome = new TextBox();
            txtEstoqueAtual = new TextBox();
            txtValor = new TextBox();
            btnCad = new Button();
            txtEstoqueMinimo = new TextBox();
            panel2 = new Panel();
            btnEditar = new Button();
            panel3 = new Panel();
            txtExcluir = new TextBox();
            btnExcluir = new Button();
            btnVoltar = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDados).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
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
            dgvDados.CellClick += dgvDados_CellClick;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(713, 262);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(75, 23);
            btnListar.TabIndex = 1;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(19, 20);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por Id";
            txtBuscar.Size = new Size(100, 23);
            txtBuscar.TabIndex = 2;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(30, 49);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(txtBuscar);
            panel1.Controls.Add(btnBuscar);
            panel1.Location = new Point(23, 72);
            panel1.Name = "panel1";
            panel1.Size = new Size(142, 100);
            panel1.TabIndex = 4;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(24, 21);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome do Produto";
            txtNome.Size = new Size(100, 23);
            txtNome.TabIndex = 5;
            // 
            // txtEstoqueAtual
            // 
            txtEstoqueAtual.Location = new Point(24, 63);
            txtEstoqueAtual.Name = "txtEstoqueAtual";
            txtEstoqueAtual.PlaceholderText = "Estoque Atual";
            txtEstoqueAtual.Size = new Size(100, 23);
            txtEstoqueAtual.TabIndex = 6;
            txtEstoqueAtual.TextChanged += txtEstoqueAtual_TextChanged;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(172, 63);
            txtValor.Name = "txtValor";
            txtValor.PlaceholderText = "Valor";
            txtValor.Size = new Size(100, 23);
            txtValor.TabIndex = 7;
            txtValor.TextChanged += txtValor_TextChanged;
            // 
            // btnCad
            // 
            btnCad.Location = new Point(184, 110);
            btnCad.Name = "btnCad";
            btnCad.Size = new Size(75, 23);
            btnCad.TabIndex = 9;
            btnCad.Text = "Cadastrar";
            btnCad.UseVisualStyleBackColor = true;
            btnCad.Click += btnCad_Click;
            // 
            // txtEstoqueMinimo
            // 
            txtEstoqueMinimo.Location = new Point(172, 21);
            txtEstoqueMinimo.Name = "txtEstoqueMinimo";
            txtEstoqueMinimo.PlaceholderText = "Estoque Mínimo";
            txtEstoqueMinimo.Size = new Size(100, 23);
            txtEstoqueMinimo.TabIndex = 10;
            txtEstoqueMinimo.TextChanged += txtEstoqueMinimo_TextChanged;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDark;
            panel2.Controls.Add(btnEditar);
            panel2.Controls.Add(txtNome);
            panel2.Controls.Add(txtEstoqueMinimo);
            panel2.Controls.Add(txtEstoqueAtual);
            panel2.Controls.Add(btnCad);
            panel2.Controls.Add(txtValor);
            panel2.Location = new Point(248, 71);
            panel2.Name = "panel2";
            panel2.Size = new Size(297, 150);
            panel2.TabIndex = 11;
            // 
            // btnEditar
            // 
            btnEditar.Enabled = false;
            btnEditar.Location = new Point(39, 110);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlDark;
            panel3.Controls.Add(txtExcluir);
            panel3.Controls.Add(btnExcluir);
            panel3.Location = new Point(626, 72);
            panel3.Name = "panel3";
            panel3.Size = new Size(142, 100);
            panel3.TabIndex = 5;
            // 
            // txtExcluir
            // 
            txtExcluir.Location = new Point(19, 20);
            txtExcluir.Name = "txtExcluir";
            txtExcluir.PlaceholderText = "Excluir por Id";
            txtExcluir.Size = new Size(100, 23);
            txtExcluir.TabIndex = 2;
            txtExcluir.TextChanged += txtExcluir_TextChanged;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(30, 49);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 3;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(693, 22);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 23);
            btnVoltar.TabIndex = 12;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 266);
            label1.Name = "label1";
            label1.Size = new Size(231, 15);
            label1.TabIndex = 13;
            label1.Text = "Clique nos campos para atualizar os dados";
            // 
            // F_CadProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btnVoltar);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnListar);
            Controls.Add(dgvDados);
            Name = "F_CadProdutos";
            Text = "F_CadProdutos";
            Click += F_CadProdutos_Click;
            ((System.ComponentModel.ISupportInitialize)dgvDados).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDados;
        private Button btnListar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Panel panel1;
        private TextBox txtEstoqueAtual;
        private TextBox txtNome;
        private TextBox txtValor;
        private Button btnCad;
        private TextBox txtEstoqueMinimo;
        private Panel panel2;
        private Button btnEditar;
        private Panel panel3;
        private TextBox txtExcluir;
        private Button btnExcluir;
        private Button btnVoltar;
        private Label label1;
    }
}