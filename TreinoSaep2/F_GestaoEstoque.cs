using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Pkcs;

namespace TreinoSaep2
{
    public partial class F_GestaoEstoque : Form
    {
        string conexao = "Server=localhost;Database=floricultura_db;User=root;Password=;";
        string nomeParametro;
        int idUser;
        public F_GestaoEstoque(string Parametro)
        {
            InitializeComponent();
            nomeParametro = Parametro;
            Aviso();
        }

        private void Aviso()
        {
            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                conn.Open();
                string query = "Select * From produtos";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow linha in dt.Rows)
                {
                    int qtdMinima = Convert.ToInt32(linha["estoqueMinimo"]);
                    int qtdAtual = Convert.ToInt32(linha["estoqueAtual"]);
                    if (qtdMinima >= qtdAtual)
                    {
                        MessageBox.Show("Alguns produtos alcançaram a quantidade mínima");
                        return;
                    }
                }
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();
            Aviso();
        }
        private void Listar()
        {
            dgvDados.Columns.Clear();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    string queryListar = "Select * From produtos ORDER BY nome ASC;";
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(queryListar, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvDados.DataSource = dt;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Movimentar()
        {
            char operador = 's';

            if (cmbTipo.Text == "Entrada")
            {
                operador = '+';
            }
            else if (cmbTipo.Text == "Saída")
            {
                operador = '-';
            }
            else
            {
                MessageBox.Show("Escolha o tipo da movimentação");
                return;
            }

            if (operador == '-')
            {
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    string query = "Select estoqueAtual FROM produtos WHERE idProdutos = @id;";
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtIdProduto.Text.Trim());
                        using (var ler = cmd.ExecuteReader())
                        {
                            if (ler.Read())
                            {
                                int qtd_atual = Convert.ToInt32(ler["estoqueAtual"].ToString());

                                if (Convert.ToInt32(txtQuantidade.Text) > qtd_atual)
                                {
                                    MessageBox.Show("Não tem essa quantidade em estoque");
                                    return;
                                }
                            }

                            else
                            {
                                MessageBox.Show("Deu pau, em verificar a quantidade para retirar");
                            }
                        }
                    }
                }
            }
            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                string nomeProduto;
                conn.Open();
                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {

                        string queryIdUser = "Select idUsuario From usuario WHERE nome = @nome";

                        string queryMovimentacao = "INSERT INTO movimentacao (idUsuario, idProdutos, nomeProduto, nomeUsuario, tipo," +
                            "data, quantidade) " +
                            "Values (@idUsuario, @idProdutos, @nomeProduto, @nomeUsuario, @tipo, @data, @quantidade);";

                        string queryAtualizar = $"UPDATE produtos SET estoqueAtual = estoqueAtual {operador} @estoqueAtual WHERE idProdutos = @id;";

                        string queryNomeProduto = "Select nome FROM PRODUTOS WHERE idProdutos = @id;";

                        using (MySqlCommand cmdNomeProduto = new MySqlCommand(queryNomeProduto, conn, transaction))
                        {
                            cmdNomeProduto.Parameters.AddWithValue("@id", txtIdProduto.Text.Trim());
                            using (var lerNomeProduto = cmdNomeProduto.ExecuteReader())
                            {
                                if (lerNomeProduto.Read())
                                {
                                    nomeProduto = lerNomeProduto["nome"].ToString();
                                }
                                else
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Erro de usuário");
                                    return;
                                }
                            }
                        }

                        using (MySqlCommand cmdUser = new MySqlCommand(queryIdUser, conn, transaction))
                        {
                            cmdUser.Parameters.AddWithValue("@nome", nomeParametro);
                            using (var lerIdUser = cmdUser.ExecuteReader())
                            {
                                if (lerIdUser.Read())
                                {
                                    idUser = Convert.ToInt32(lerIdUser["idUsuario"].ToString());
                                }
                                else
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Erro de usuário");
                                    return;
                                }
                            }

                            if (operador == '+')
                            {
                                using (MySqlCommand cmdMovimentacao = new MySqlCommand(queryMovimentacao, conn, transaction))
                                {
                                    cmdMovimentacao.Parameters.AddWithValue("@idUsuario", idUser);
                                    cmdMovimentacao.Parameters.AddWithValue("@idProdutos", txtIdProduto.Text.Trim());
                                    cmdMovimentacao.Parameters.AddWithValue("@nomeProduto", nomeProduto);
                                    cmdMovimentacao.Parameters.AddWithValue("@nomeUsuario", nomeParametro);
                                    cmdMovimentacao.Parameters.AddWithValue("@tipo", "Entrada");
                                    cmdMovimentacao.Parameters.AddWithValue("@data", mkdData.Text.Trim());
                                    cmdMovimentacao.Parameters.AddWithValue("@quantidade", txtQuantidade.Text.Trim());
                                    cmdMovimentacao.ExecuteNonQuery();
                                }
                            }

                            else
                            {
                                using (MySqlCommand cmdMovimentacao = new MySqlCommand(queryMovimentacao, conn, transaction))
                                {
                                    cmdMovimentacao.Parameters.AddWithValue("@idUsuario", idUser);
                                    cmdMovimentacao.Parameters.AddWithValue("@idProdutos", txtIdProduto.Text.Trim());
                                    cmdMovimentacao.Parameters.AddWithValue("@nomeProduto", nomeProduto);
                                    cmdMovimentacao.Parameters.AddWithValue("@nomeUsuario", nomeParametro);
                                    cmdMovimentacao.Parameters.AddWithValue("@tipo", "Entrada");
                                    cmdMovimentacao.Parameters.AddWithValue("@data", mkdData.Text.Trim());
                                    cmdMovimentacao.Parameters.AddWithValue("@quantidade", txtQuantidade.Text.Trim());
                                    cmdMovimentacao.ExecuteNonQuery();
                                }
                            }

                            using (MySqlCommand cmdAtualizar = new MySqlCommand(queryAtualizar, conn, transaction))
                            {
                                cmdAtualizar.Parameters.AddWithValue("@estoqueAtual", txtQuantidade.Text.Trim());
                                cmdAtualizar.Parameters.AddWithValue("@id", txtIdProduto.Text.Trim());
                                cmdAtualizar.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Movimentação feita");
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show(ex.Message);
                    }

                }

            }
        }

        private void btnMovimentar_Click(object sender, EventArgs e)
        {
            Movimentar();
        }

        private void txtIdProduto_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdProduto.Text, out int resultado))
            {
                txtIdProduto.Text = "";
				txtIdProduto.Focus();
            }
        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {
			if (!int.TryParse(txtQuantidade.Text, out int resultado))
			{
				txtQuantidade.Text = "";
				txtQuantidade.Focus();
			}
		}
    }
}
