using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TreinoSaep2
{
    public partial class F_TelaPrincipal : Form
    {
        string conexao = "Server=localhost;Database=floricultura_db;User=root;Password=;";
        string nomeParametro;
        public F_TelaPrincipal(string parametro)
        {
            InitializeComponent();
            nomeParametro = parametro;
            label1.Text = "Seja Bem-Vindo " + nomeParametro;
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_Login f = new F_Login();
            this.Hide();
            f.Show();

        }

        private void btnCad_Click(object sender, EventArgs e)
        {
            F_CadProdutos f = new F_CadProdutos(nomeParametro);
            this.Hide();
            f.Show();
        }

        private void btnEstoque_Click(object sender, EventArgs e)
        {
            F_GestaoEstoque f = new F_GestaoEstoque(nomeParametro);
            this.Hide();
            f.Show();
        }
    }
}
