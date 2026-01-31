using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace ClienteCRUD.Models.Database
{
    public class DatabaseConnection
    {
        private static string connectionString = "Server=187.84.234.202;Port=5004;Database=db_crud_cliente;Uid=crudcliente;Pwd=ow@282613;";
        
        public static MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection connection = new MySqlConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar com o banco de dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        
        public static void CreateTableIfNotExists()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    if (conn == null) return;
                    
                    string query = @"
                    CREATE TABLE IF NOT EXISTS clientes (
                        id INT PRIMARY KEY AUTO_INCREMENT,
                        tipo_pessoa ENUM('F', 'J') NOT NULL DEFAULT 'F',
                        nome VARCHAR(150) NOT NULL,
                        cpf_cnpj VARCHAR(20),
                        rg_ie VARCHAR(30) NOT NULL,
                        telefone VARCHAR(20) NOT NULL,
                        email VARCHAR(100),
                        endereco VARCHAR(100) NOT NULL,
                        cidade VARCHAR(80) NOT NULL,
                        estado CHAR(2) NOT NULL,
                        cep NUMERIC(8) NOT NULL,
                        limite_de_credito NUMERIC(11,2) NOT NULL,
                        observacoes TEXT
                    )";
                    
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao criar tabela: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}