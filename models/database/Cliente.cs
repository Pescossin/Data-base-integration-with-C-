using System;

namespace ClienteCRUD.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string TipoPessoa { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string RgIe { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public string Endereco { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Cep { get; set; }
        public decimal LimiteCredito { get; set; }
        public string Observacoes { get; set; }
        
        public Cliente()
        {
            TipoPessoa = "F";
        }
    }
}