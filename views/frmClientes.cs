using ClienteCRUD.Controllers;
using ClienteCRUD.Models;
using ClienteCRUD.Utils;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace ClienteCRUD.Views
{
    public partial class frmClientes : Form
    {
        private ClienteController _controller;
        private Cliente _clienteAtual;
        private bool _editando;
        
        public frmClientes()
        {
            InitializeComponent();
            _controller = new ClienteController();
            _clienteAtual = new Cliente();
            _editando = false;
        }
        
        private void frmClientes_Load(object sender, EventArgs e)
        {
            Database.DatabaseConnection.CreateTableIfNotExists();
            CarregarEstados();
            LimparCampos();
            HabilitarCampos(false);
        }
        
        private void CarregarEstados()
        {
            string[] estados = {
                "AC", "AL", "AM", "AP", "BA", "CE", "DF", "ES", "GO", "MA", 
                "MG", "MS", "MT", "PA", "PB", "PE", "PI", "PR", "RJ", "RN", 
                "RO", "RR", "RS", "SC", "SE", "SP", "TO"
            };
            
            cmbEstado.Items.AddRange(estados);
        }
        
        private void rbPessoaFisica_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPessoaFisica.Checked)
            {
                lblCpfCnpj.Text = "CPF:";
                lblRgIe.Text = "RG:";
                mtxtCpfCnpj.Mask = "000,000,000-00";
                txtRgIe.MaxLength = 30;
                btnValidarCpfCnpj.Text = "Validar CPF";
            }
        }
        
        private void rbPessoaJuridica_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPessoaJuridica.Checked)
            {
                lblCpfCnpj.Text = "CNPJ:";
                lblRgIe.Text = "IE:";
                mtxtCpfCnpj.Mask = "00,000,000/0000-00";
                txtRgIe.MaxLength = 20;
                btnValidarCpfCnpj.Text = "Validar CNPJ";
            }
        }
        
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            HabilitarCampos(true);
            _editando = false;
            _clienteAtual = new Cliente();
            txtNome.Focus();
        }
        
        private void btnGravar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                try
                {
                    PreencherCliente();
                    
                    bool sucesso;
                    
                    if (_editando)
                    {
                        sucesso = _controller.Atualizar(_clienteAtual);
                    }
                    else
                    {
                        sucesso = _controller.Inserir(_clienteAtual);
                    }
                    
                    if (sucesso)
                    {
                        MessageBox.Show("Cliente salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimparCampos();
                        HabilitarCampos(false);
                        _editando = false;
                    }
                    else
                    {
                        MessageBox.Show("Erro ao salvar cliente.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            HabilitarCampos(false);
            _editando = false;
        }
        
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (_clienteAtual != null && _clienteAtual.Id > 0)
            {
                if (MessageBox.Show("Tem certeza que deseja excluir este cliente?", "Confirmação", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (_controller.Excluir(_clienteAtual.Id))
                        {
                            MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LimparCampos();
                            HabilitarCampos(false);
                            _editando = false;
                        }
                        else
                        {
                            MessageBox.Show("Erro ao excluir cliente.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione um cliente para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        private async void btnValidarCpfCnpj_Click(object sender, EventArgs e)
        {
            string cpfCnpj = mtxtCpfCnpj.Text.Replace(",", "").Replace("-", "").Replace("/", "").Replace(".", "");
            
            if (string.IsNullOrWhiteSpace(cpfCnpj))
            {
                MessageBox.Show("Informe o CPF ou CNPJ para validar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            BrasilAPIService apiService = new BrasilAPIService();
            bool valido = false;
            
            if (rbPessoaFisica.Checked)
            {
                valido = await apiService.ValidarCpf(cpfCnpj);
            }
            else
            {
                valido = await apiService.ValidarCnpj(cpfCnpj);
            }
            
            if (valido)
            {
                MessageBox.Show("Documento válido!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Documento inválido!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (_clienteAtual != null && _clienteAtual.Id > 0)
            {
                PDFGenerator.ImprimirFichaCliente(_clienteAtual);
            }
            else
            {
                MessageBox.Show("Selecione um cliente para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            frmConsulta formConsulta = new frmConsulta();
            formConsulta.ClienteSelecionado += (s, cliente) => {
                if (cliente != null)
                {
                    PreencherFormulario(cliente);
                    HabilitarCampos(true);
                    _editando = true;
                }
            };
            formConsulta.ShowDialog();
        }
        
        private void btnGraficos_Click(object sender, EventArgs e)
        {
            frmGraficos formGraficos = new frmGraficos();
            formGraficos.ShowDialog();
        }
        
        private void LimparCampos()
        {
            rbPessoaFisica.Checked = true;
            txtNome.Clear();
            mtxtCpfCnpj.Clear();
            txtRgIe.Clear();
            mtxtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();
            txtCidade.Clear();
            cmbEstado.SelectedIndex = -1;
            mtxtCep.Clear();
            txtLimiteCredito.Clear();
            txtObservacoes.Clear();
        }
        
        private void HabilitarCampos(bool habilitar)
        {
            gbTipoPessoa.Enabled = habilitar;
            txtNome.Enabled = habilitar;
            mtxtCpfCnpj.Enabled = habilitar;
            txtRgIe.Enabled = habilitar;
            mtxtTelefone.Enabled = habilitar;
            txtEmail.Enabled = habilitar;
            txtEndereco.Enabled = habilitar;
            txtCidade.Enabled = habilitar;
            cmbEstado.Enabled = habilitar;
            mtxtCep.Enabled = habilitar;
            txtLimiteCredito.Enabled = habilitar;
            txtObservacoes.Enabled = habilitar;
            btnValidarCpfCnpj.Enabled = habilitar;
            
            btnGravar.Enabled = habilitar;
            btnCancelar.Enabled = habilitar;
            btnExcluir.Enabled = habilitar && _editando;
        }
        
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }
            
            string cpfCnpj = mtxtCpfCnpj.Text.Replace(",", "").Replace("-", "").Replace("/", "").Replace(".", "");
            
            if (rbPessoaJuridica.Checked && string.IsNullOrWhiteSpace(cpfCnpj))
            {
                MessageBox.Show("Informe o CNPJ.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtCpfCnpj.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(txtRgIe.Text))
            {
                MessageBox.Show(rbPessoaFisica.Checked ? "Informe o RG." : "Informe a IE.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRgIe.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(mtxtTelefone.Text.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "")))
            {
                MessageBox.Show("Informe o telefone.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtTelefone.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(txtEndereco.Text))
            {
                MessageBox.Show("Informe o endereço.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEndereco.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(txtCidade.Text))
            {
                MessageBox.Show("Informe a cidade.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCidade.Focus();
                return false;
            }
            
            if (cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione o estado.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return false;
            }
            
            string cep = mtxtCep.Text.Replace("-", "");
            if (string.IsNullOrWhiteSpace(cep) || cep.Length != 8)
            {
                MessageBox.Show("Informe um CEP válido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtCep.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(txtLimiteCredito.Text) || !decimal.TryParse(txtLimiteCredito.Text, out decimal limite))
            {
                MessageBox.Show("Informe um limite de crédito válido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLimiteCredito.Focus();
                return false;
            }
            
            return true;
        }
        
        private void PreencherCliente()
        {
            _clienteAtual.TipoPessoa = rbPessoaFisica.Checked ? "F" : "J";
            _clienteAtual.Nome = txtNome.Text;
            _clienteAtual.CpfCnpj = mtxtCpfCnpj.Text.Replace(",", "").Replace("-", "").Replace("/", "").Replace(".", "");
            _clienteAtual.RgIe = txtRgIe.Text;
            _clienteAtual.Telefone = mtxtTelefone.Text.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
            _clienteAtual.Email = txtEmail.Text;
            _clienteAtual.Endereco = txtEndereco.Text;
            _clienteAtual.Cidade = txtCidade.Text;
            _clienteAtual.Estado = cmbEstado.SelectedItem.ToString();
            _clienteAtual.Cep = mtxtCep.Text.Replace("-", "");
            _clienteAtual.LimiteCredito = decimal.Parse(txtLimiteCredito.Text);
            _clienteAtual.Observacoes = txtObservacoes.Text;
        }
        
        private void PreencherFormulario(Cliente cliente)
        {
            _clienteAtual = cliente;
            
            if (cliente.TipoPessoa == "F")
            {
                rbPessoaFisica.Checked = true;
                mtxtCpfCnpj.Mask = "000,000,000-00";
                mtxtCpfCnpj.Text = FormatCPF(cliente.CpfCnpj);
                lblRgIe.Text = "RG:";
            }
            else
            {
                rbPessoaJuridica.Checked = true;
                mtxtCpfCnpj.Mask = "00,000,000/0000-00";
                mtxtCpfCnpj.Text = FormatCNPJ(cliente.CpfCnpj);
                lblRgIe.Text = "IE:";
            }
            
            txtNome.Text = cliente.Nome;
            txtRgIe.Text = cliente.RgIe;
            mtxtTelefone.Text = FormatTelefone(cliente.Telefone);
            txtEmail.Text = cliente.Email;
            txtEndereco.Text = cliente.Endereco;
            txtCidade.Text = cliente.Cidade;
            cmbEstado.SelectedItem = cliente.Estado;
            mtxtCep.Text = FormatCEP(cliente.Cep);
            txtLimiteCredito.Text = cliente.LimiteCredito.ToString("N2");
            txtObservacoes.Text = cliente.Observacoes;
        }
        
        private string FormatCPF(string cpf)
        {
            if (string.IsNullOrEmpty(cpf) || cpf.Length != 11) return cpf;
            return $"{cpf.Substring(0, 3)}.{cpf.Substring(3, 3)}.{cpf.Substring(6, 3)}-{cpf.Substring(9, 2)}";
        }
        
        private string FormatCNPJ(string cnpj)
        {
            if (string.IsNullOrEmpty(cnpj) || cnpj.Length != 14) return cnpj;
            return $"{cnpj.Substring(0, 2)}.{cnpj.Substring(2, 3)}.{cnpj.Substring(5, 3)}/{cnpj.Substring(8, 4)}-{cnpj.Substring(12, 2)}";
        }
        
        private string FormatTelefone(string telefone)
        {
            if (string.IsNullOrEmpty(telefone)) return telefone;
            
            if (telefone.Length == 10)
            {
                return $"({telefone.Substring(0, 2)}) {telefone.Substring(2, 4)}-{telefone.Substring(6, 4)}";
            }
            else if (telefone.Length == 11)
            {
                return $"({telefone.Substring(0, 2)}) {telefone.Substring(2, 5)}-{telefone.Substring(7, 4)}";
            }
            
            return telefone;
        }
        
        private string FormatCEP(string cep)
        {
            if (string.IsNullOrEmpty(cep) || cep.Length != 8) return cep;
            return $"{cep.Substring(0, 5)}-{cep.Substring(5, 3)}";
        }
    }
}