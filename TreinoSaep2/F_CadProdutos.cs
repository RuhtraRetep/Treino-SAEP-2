using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Pkcs;

namespace TreinoSaep2
{
    public partial class F_CadProdutos : Form
    {
        string conexao = "Server=localhost;Database=floricultura_db;User=root;Password=;";
        string nomeParametro;
        int id;
        public F_CadProdutos(string parametro)
        {
            InitializeComponent();
            nomeParametro = parametro;
            Listar();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void Listar()
        {
            string query = "SELECT * FROM produtos;";
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexao))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvDados.DataSource = dt;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void Buscar()
        {
            string queryBuscar = "Select * FROM produtos WHERE idProdutos = @id;";

            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                MySqlCommand cmd = new MySqlCommand(queryBuscar, conn);
                cmd.Parameters.AddWithValue("@id", txtBuscar.Text.Trim());
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvDados.Columns.Clear();
                dgvDados.DataSource = dt;
            }
        }


        private void CadProduto()
        {
            if (string.IsNullOrEmpty(txtNome.Text) || string.IsNullOrEmpty(txtValor.Text) ||
                string.IsNullOrEmpty(txtEstoqueAtual.Text) || string.IsNullOrEmpty(txtEstoqueMinimo.Text))
            {
                MessageBox.Show("Preencha todos os campos");
                return;
            }
            
                using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    int idProduto;
                    string idUser;

                    string queryIdUser = "Select idUsuario From usuario WHERE nome = @nome";

                    string queryId = "Select idProdutos From produtos WHERE nome = @nome";

                    string query = "INSERT INTO produtos (nome, estoqueAtual, estoqueMinimo, valor) " +
                        "Values(@nome, @estoqueAtual , @estoqueMinimo, @valor);";

                    string insert = "INSERT INTO movimentacao (nomeProduto, nomeUsuario, idUsuario, idProdutos, tipo, quantidade) " +
                        "Values (@nomeProduto, @nomeUsuario, @idUsuario, @idProduto, @tipo, @quantidade);";



                    MySqlCommand cmd = new MySqlCommand(query, conn, transaction);
                    cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@valor", txtValor.Text.Trim());
                    cmd.Parameters.AddWithValue("@estoqueAtual", txtEstoqueAtual.Text.Trim());
                    cmd.Parameters.AddWithValue("@estoqueMinimo", txtEstoqueMinimo.Text.Trim());
                    cmd.ExecuteNonQuery();

                    MySqlCommand cmd1 = new MySqlCommand(queryId, conn, transaction);
                    cmd1.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    using (var lerId = cmd1.ExecuteReader())
                    {
                        if (lerId.Read())
                        {
                            idProduto = Convert.ToInt32(lerId["idProdutos"].ToString());
                        }
                        else
                        {
                            transaction.Rollback();
                            MessageBox.Show("Produto não encontrado");
                            return;
                        }
                    }

                    MySqlCommand cmd2 = new MySqlCommand(queryIdUser, conn, transaction);
                    cmd2.Parameters.AddWithValue("@nome", nomeParametro);
                    using (var lerIdUser = cmd2.ExecuteReader())
                    {
                        if (lerIdUser.Read())
                        {
                            idUser = lerIdUser["idUsuario"].ToString();
                        }
                        else
                        {
                            transaction.Rollback();
                            MessageBox.Show("Erro de usuário");
                            return;
                        }
                    }

                    MySqlCommand cmd3 = new MySqlCommand(insert, conn, transaction);
                    cmd3.Parameters.AddWithValue("@nomeProduto", txtNome.Text.Trim());
                    cmd3.Parameters.AddWithValue("@nomeUsuario", nomeParametro);
                    cmd3.Parameters.AddWithValue("@idUsuario", idUser);
                    cmd3.Parameters.AddWithValue("@idProduto", idProduto);
                    cmd3.Parameters.AddWithValue("@tipo", "Entrada");
                    cmd3.Parameters.AddWithValue("@quantidade", txtEstoqueAtual.Text.Trim());
                    cmd3.ExecuteNonQuery();

                    transaction.Commit();


                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show(ex.Message);
                    return;
                }
            }

            MessageBox.Show("Produto Cadastrado!!!!");
        }

        private void btnCad_Click(object sender, EventArgs e)
        {
            CadProduto();
        }

        private void dgvDados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvDados.Rows[e.RowIndex];
                id = Convert.ToInt32(linha.Cells["idProdutos"].Value?.ToString());
                string nome = linha.Cells["nome"].Value?.ToString();
                string estoqueMinimo = linha.Cells["estoqueAtual"].Value?.ToString();
                string valor = linha.Cells["valor"].Value?.ToString();

                txtNome.Text = nome;
                txtEstoqueMinimo.Text = estoqueMinimo;
                txtValor.Text = valor;

                txtEstoqueAtual.Visible = false;
                btnCad.Enabled = false;
                btnEditar.Enabled = true;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (btnEditar.Enabled)
            {
                Alterar();
                btnEditar.Enabled = false;
                btnCad.Enabled = true;
                txtEstoqueAtual.Visible = true;

                txtNome.Text = string.Empty;
                txtEstoqueAtual.Text = string.Empty;
                txtEstoqueMinimo.Text = string.Empty;
                txtValor.Text = string.Empty;

                Listar();
            }
        }

        private void Alterar()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    string query = "UPDATE produtos SET nome = @nome, estoqueAtual = @estoqueAtual, " +
                        "estoqueMinimo = @estoqueMinimo, valor = @valor WHERE idProdutos = @id;";
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@estoqueAtual", txtEstoqueAtual.Text.Trim());
                    cmd.Parameters.AddWithValue("@estoqueMinimo", txtEstoqueMinimo.Text.Trim());
                    cmd.Parameters.AddWithValue("@valor", txtValor.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                }

                MessageBox.Show("Alterações feita com sucesso");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Algum erro na hora de alterar " + ex.Message);
            }

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
            Listar();

        }

        private void Excluir()
        {

            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    conn.Open();
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string queryFilho = "DELETE FROM movimentacao WHERE idProdutos = @id";
                            using (MySqlCommand cmd1 = new MySqlCommand(queryFilho, conn, transaction))
                            {
                                cmd1.Parameters.AddWithValue("id", txtExcluir.Text.Trim());
                                cmd1.ExecuteNonQuery();
                            }

                            string queryPai = "DELETE FROM produtos WHERE idProdutos = @id";
                            using (MySqlCommand cmd = new MySqlCommand(queryPai, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("id", txtExcluir.Text.Trim());
                                cmd.ExecuteNonQuery();
                            }
                            transaction.Commit();
                            MessageBox.Show("Produto Excluído");
                            txtExcluir.Text = string.Empty;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show(ex.Message);
                            txtExcluir.Text = string.Empty;
                        }
                    }

                }
            }

            catch (Exception papagaio)
            {
                MessageBox.Show("Deu erro na hora de excluir " + papagaio.Message);
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_TelaPrincipal f = new F_TelaPrincipal(nomeParametro);
            this.Hide();
            f.Show();
        }

        private void F_CadProdutos_Click(object sender, EventArgs e)
        {
            if (btnEditar.Enabled)
            {
                btnEditar.Enabled = false;
                btnCad.Enabled = true;
                txtEstoqueAtual.Visible = true;

                txtNome.Text = string.Empty;
                txtEstoqueAtual.Text = string.Empty;
                txtEstoqueMinimo.Text = string.Empty;
                txtValor.Text = string.Empty;
            }
        }

        private void txtEstoqueAtual_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEstoqueAtual.Text, out int resultado))
            {
                txtEstoqueAtual.Text = "";
                txtEstoqueAtual.Focus();
            }
        }

        private void txtEstoqueMinimo_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEstoqueMinimo.Text, out int resultado))
            {
                txtEstoqueMinimo.Text = "";
                txtEstoqueMinimo.Focus();
            }
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtEstoqueAtual.Text, out decimal resultado))
            {
                txtValor.Text = "";
                txtValor.Focus();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBuscar.Text, out int resultado))
            {
                txtBuscar.Text = "";
                txtBuscar.Focus();
            }
        }

        private void txtExcluir_TextChanged(object sender, EventArgs e)
        {
			if (!int.TryParse(txtExcluir.Text, out int resultado))
			{
				txtExcluir.Text = "";
				txtExcluir.Focus();
			}
		}
    }
}
