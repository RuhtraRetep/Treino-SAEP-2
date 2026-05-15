namespace TreinoSaep2
{
    partial class F_TelaPrincipal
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
            btnCad = new Button();
            btnEstoque = new Button();
            label1 = new Label();
            btnVoltar = new Button();
            SuspendLayout();
            // 
            // btnCad
            // 
            btnCad.Location = new Point(218, 155);
            btnCad.Name = "btnCad";
            btnCad.Size = new Size(117, 60);
            btnCad.TabIndex = 0;
            btnCad.Text = "Cadastro de Itens";
            btnCad.UseVisualStyleBackColor = true;
            btnCad.Click += btnCad_Click;
            // 
            // btnEstoque
            // 
            btnEstoque.Location = new Point(427, 155);
            btnEstoque.Name = "btnEstoque";
            btnEstoque.Size = new Size(106, 60);
            btnEstoque.TabIndex = 1;
            btnEstoque.Text = "Gestão de Estoque";
            btnEstoque.UseVisualStyleBackColor = true;
            btnEstoque.Click += btnEstoque_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(527, 35);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(663, 40);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(75, 23);
            btnVoltar.TabIndex = 3;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // F_TelaPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltar);
            Controls.Add(label1);
            Controls.Add(btnEstoque);
            Controls.Add(btnCad);
            Name = "F_TelaPrincipal";
            Text = "F_TelaPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCad;
        private Button btnEstoque;
        private Label label1;
        private Button btnVoltar;
    }
}