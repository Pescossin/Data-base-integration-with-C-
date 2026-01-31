using ClienteCRUD.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace ClienteCRUD.Controllers
{
    public class ClienteController
    {
        public bool Inserir(Cliente cliente)
        {
            using (MySqlConnection conn = Database.DatabaseConnection.GetConnection())
            {
                if (conn == null) return false;
                
                string query = @"INSERT INTO clientes 
                                (tipo_pessoa, nome, cpf_cnpj, rg_ie, telefone, email, endereco, cidade, estado, cep, limite_de_credito, observacoes) 
                                VALUES 
                                (@tipo_pessoa, @nome, @cpf_cnpj, @rg_ie, @telefone, @email, @endereco, @cidade, @estado, @cep, @limite_de_credito, @observacoes)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                PreencherParametros(cliente, cmd);
                
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Atualizar(Cliente cliente)
        {
            using (MySqlConnection conn = Database.DatabaseConnection.GetConnection())
            {
                if (conn == null) return false;
                
                string query = @"UPDATE clientes SET 
                                tipo_pessoa = @tipo_pessoa, 
                                nome = @nome, 
                                cpf_cnpj = @cpf_cnpj, 
                                rg_ie = @rg_ie, 
                                telefone = @telefone, 
                                email = @email, 
                                endereco = @endereco, 
                                cidade = @cidade, 
                                estado = @estado, 
                                cep = @cep, 
                                limite_de_credito = @limite_de_credito, 
                                observacoes = @observacoes 
                                WHERE id = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", cliente.Id);
                PreencherParametros(cliente, cmd);
                
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Excluir(int id)
        {
            using (MySqlConnection conn = Database.DatabaseConnection.GetConnection())
            {
                if (conn == null) return false;
                
                string query = "DELETE FROM clientes WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Cliente BuscarPorId(int id)
        {
            using (MySqlConnection conn = Database.DatabaseConnection.GetConnection())
            {
                if (conn == null) return null;
                
                string query = "SELECT * FROM clientes WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return PreencherCliente(reader);
                    }
                }
                
                return null;
            }
        }

        public List<Cliente> ListarTodos()
        {
            List<Cliente> clientes = new List<Cliente>();
            
            using (MySqlConnection conn = Database.DatabaseConnection.GetConnection())
            {
                if (conn == null) return clientes;
                
                string query = "SELECT * FROM clientes ORDER BY nome";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clientes.Add(PreencherCliente(reader));
                    }
                }
            }
            
            return clientes;
        }
        
        public List<Cliente> ListarPorLimiteCredito(bool ascendente = true)
        {
            List<Cliente> clientes = new List<Cliente>();
            
            using (MySqlConnection conn = Database.DatabaseConnection.GetConnection())
            {
                if (conn == null) return clientes;
                
                string order = ascendente ? "ASC" : "DESC";
                string query = $"SELECT * FROM clientes ORDER BY limite_de_credito {order}";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clientes.Add(PreencherCliente(reader));
                    }
                }
            }
            
            return clientes;
        }

        private void PreencherParametros(Cliente cliente, MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@tipo_pessoa", cliente.TipoPessoa);
            cmd.Parameters.AddWithValue("@nome", cliente.Nome);
            cmd.Parameters.AddWithValue("@cpf_cnpj", cliente.CpfCnpj);
            cmd.Parameters.AddWithValue("@rg_ie", cliente.RgIe);
            cmd.Parameters.AddWithValue("@telefone", cliente.Telefone);
            cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(cliente.Email) ? (object)DBNull.Value : cliente.Email);
            cmd.Parameters.AddWithValue("@endereco", cliente.Endereco);
            cmd.Parameters.AddWithValue("@cidade", cliente.Cidade);
            cmd.Parameters.AddWithValue("@estado", cliente.Estado);
            cmd.Parameters.AddWithValue("@cep", cliente.Cep);
            cmd.Parameters.AddWithValue("@limite_de_credito", cliente.LimiteCredito);
            cmd.Parameters.AddWithValue("@observacoes", string.IsNullOrEmpty(cliente.Observacoes) ? (object)DBNull.Value : cliente.Observacoes);
        }

        private Cliente PreencherCliente(MySqlDataReader reader)
        {
            return new Cliente
            {
                Id = Convert.ToInt32(reader["id"]),
                TipoPessoa = reader["tipo_pessoa"].ToString(),
                Nome = reader["nome"].ToString(),
                CpfCnpj = reader["cpf_cnpj"].ToString(),
                RgIe = reader["rg_ie"].ToString(),
                Telefone = reader["telefone"].ToString(),
                Email = reader["email"] is DBNull ? null : reader["email"].ToString(),
                Endereco = reader["endereco"].ToString(),
                Cidade = reader["cidade"].ToString(),
                Estado = reader["estado"].ToString(),
                Cep = reader["cep"].ToString(),
                LimiteCredito = Convert.ToDecimal(reader["limite_de_credito"]),
                Observacoes = reader["observacoes"] is DBNull ? null : reader["observacoes"].ToString()
            };
        }
    }
}