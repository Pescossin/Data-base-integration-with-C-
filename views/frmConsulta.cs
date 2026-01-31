using ClienteCRUD.Controllers;
using ClienteCRUD.Models;
using ClienteCRUD.Utils;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ClienteCRUD.Views
{
    public partial class frmConsulta : Form
    {
        private ClienteController _controller;
        public event EventHandler<Cliente> ClienteSelecionado;
        
        public frmConsulta()
        {
            InitializeComponent();
            _controller = new ClienteController();
        }
        
        private void frmConsulta_Load(object sender, EventArgs e)
        {
            CarregarClientes();
        }
        
        private void CarregarClientes()
        {
            try
            {
                List<Cliente> clientes = _controller.ListarTodos();
                dgvClientes.DataSource = clientes;
                
                // Configurar colunas
                dgvClientes.Columns["Id"].Visible = false;
                dgvClientes.Columns["TipoPessoa"].Visible = false;
                dgvClientes.Columns["RgIe"].Visible = false;
                dgvClientes.Columns["Email"].Visible = false;
                dgvClientes.Columns["Endereco"].Visible = false;
                dgvClientes.Columns["Cep"].Visible = false;
                dgvClientes.Columns["LimiteCredito"].Visible = false;
                dgvClientes.Columns["Observacoes"].Visible = false;
                
                dgvClientes.Columns["Nome"].HeaderText = "Nome/Razão Social";
                dgvClientes.Columns["CpfCnpj"].HeaderText = "CPF/CNPJ";
                dgvClientes.Columns["Telefone"].HeaderText = "Telefone";
                dgvClientes.Columns["Cidade"].HeaderText = "Cidade";
                dgvClientes.Columns["Estado"].HeaderText = "Estado";
                
                // Ajustar largura das colunas
                dgvClientes.Columns["Nome"].Width = 250;
                dgvClientes.Columns["CpfCnpj"].Width = 150;
                dgvClientes.Columns["Telefone"].Width = 120;
                dgvClientes.Columns["Cidade"].Width = 150;
                dgvClientes.Columns["Estado"].Width = 50;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelecionarCliente();
            }
        }
        
        private void btnEditar_Click(object sender, EventArgs e)
        {
            SelecionarCliente();
        }
        
        private void SelecionarCliente()
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["Id"].Value);
                Cliente cliente = _controller.BuscarPorId(id);
                
                if (cliente != null)
                {
                    ClienteSelecionado?.Invoke(this, cliente);
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Selecione um cliente para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["Id"].Value);
                string nome = dgvClientes.SelectedRows[0].Cells["Nome"].Value.ToString();
                
                if (MessageBox.Show($"Tem certeza que deseja excluir o cliente '{nome}'?", "Confirmação", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (_controller.Excluir(id))
                        {
                            MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CarregarClientes();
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
        
        private void btnNovo_Click(object sender, EventArgs e)
        {
            frmClientes formClientes = new frmClientes();
            formClientes.ShowDialog();
            CarregarClientes();
        }
        
        private void btnImprimirLista_Click(object sender, EventArgs e)
        {
            try
            {
                List<Cliente> clientes = _controller.ListarTodos();
                PDFGenerator.ImprimirListaClientes(clientes);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao imprimir lista: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnGerarGrafico_Click(object sender, EventArgs e)
        {
            frmGraficos formGraficos = new frmGraficos();
            formGraficos.ShowDialog();
        }
        
        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}