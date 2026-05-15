using MySql.Data.MySqlClient;


namespace TreinoSaep2
{
    public partial class F_Login : Form
    {
        string conexao = "Server=localhost;Database=floricultura_db;User=root;Password=;";
		string nomeParametro;
        public F_Login()
        {
            InitializeComponent();
        }

		private void Logar()
		{


			try
			{
				using (MySqlConnection conn = new MySqlConnection(conexao))
				{
					string queryLogar = "Select nome FROM usuario WHERE login = @login AND senha = @senha;";
					conn.Open();
					MySqlCommand cmd = new MySqlCommand(queryLogar, conn);
					cmd.Parameters.AddWithValue("@senha", txtSenha.Text.Trim());
					cmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
					MySqlDataReader reader = cmd.ExecuteReader();


					if (reader.HasRows)
					{
						if (reader.Read())
						{
							var ler = reader;
							nomeParametro = ler["nome"].ToString();
							F_TelaPrincipal f = new F_TelaPrincipal(nomeParametro);
							this.Hide();
							f.Show();
						}
					}

					else
					{
						MessageBox.Show("Login ou Senha inválidos");
					}

				}
			}

			catch (Exception ex)
			{
				MessageBox.Show("Erro", "Erro Inesperado: " + ex.Message);
			}
		}

		private void btnEntrar_Click(object sender, EventArgs e)
        {
			Logar();
        }
    }
}
