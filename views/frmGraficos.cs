using ClienteCRUD.Controllers;
using ClienteCRUD.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ClienteCRUD.Views
{
    public partial class frmGraficos : Form
    {
        private ClienteController _controller;
        private List<Cliente> _clientes;
        
        public frmGraficos()
        {
            InitializeComponent();
            _controller = new ClienteController();
        }
        
        private void frmGraficos_Load(object sender, EventArgs e)
        {
            CarregarDados(true);
        }
        
        private void CarregarDados(bool ascendente)
        {
            try
            {
                _clientes = _controller.ListarPorLimiteCredito(ascendente);
                GerarGraficoBarras();
                GerarGraficoPizza();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void GerarGraficoBarras()
        {
            chartBarras.Series.Clear();
            chartBarras.Titles.Clear();
            
            // Adicionar título
            chartBarras.Titles.Add("Limite de Crédito por Cliente");
            chartBarras.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
            
            // Configurar série
            Series series = new Series("Limite de Crédito");
            series.ChartType = SeriesChartType.Bar;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "C";
            
            // Adicionar dados
            foreach (var cliente in _clientes)
            {
                DataPoint point = new DataPoint();
                point.SetValueXY(cliente.Nome, cliente.LimiteCredito);
                point.LabelToolTip = $"Nome: {cliente.Nome}\nLimite: {cliente.LimiteCredito:C}\nTelefone: {cliente.Telefone}";
                series.Points.Add(point);
            }
            
            chartBarras.Series.Add(series);
            
            // Configurar eixo Y
            chartBarras.ChartAreas[0].AxisY.LabelStyle.Format = "C";
            
            // Melhorar a legibilidade
            chartBarras.ChartAreas[0].AxisX.Interval = 1;
            chartBarras.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
        }
        
        private void GerarGraficoPizza()
        {
            chartPizza.Series.Clear();
            chartPizza.Titles.Clear();
            
            // Adicionar título
            chartPizza.Titles.Add("Distribuição do Limite de Crédito");
            chartPizza.Titles[0].Font = new Font("Arial", 14, FontStyle.Bold);
            
            // Configurar série
            Series series = new Series("Limite de Crédito");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "C";
            series["PieLabelStyle"] = "Outside";
            
            // Adicionar dados
            foreach (var cliente in _clientes)
            {
                DataPoint point = new DataPoint();
                point.SetValueXY(cliente.Nome, cliente.LimiteCredito);
                point.Label = $"{cliente.Nome}: {cliente.LimiteCredito:C}";
                point.LegendText = cliente.Nome;
                point.LabelToolTip = $"Nome: {cliente.Nome}\nLimite: {cliente.LimiteCredito:C}\nTelefone: {cliente.Telefone}";
                series.Points.Add(point);
            }
            
            chartPizza.Series.Add(series);
            
            // Melhorar a legibilidade
            chartPizza.ChartAreas[0].Area3DStyle.Enable3D = true;
        }
        
        private void btnOrdenarAZ_Click(object sender, EventArgs e)
        {
            CarregarDados(true);
        }
        
        private void btnOrdenarZA_Click(object sender, EventArgs e)
        {
            CarregarDados(false);
        }
        
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                Chart chart = tabControl1.SelectedIndex == 0 ? chartBarras : chartPizza;
                
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    chart.Printing.PrintDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao imprimir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}