using ClienteCRUD.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace ClienteCRUD.Utils
{
    public static class PDFGenerator
    {
        public static void ImprimirFichaCliente(Cliente cliente)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Salvar Ficha do Cliente";
                saveFileDialog.FileName = $"Ficha_Cliente_{cliente.Nome.Replace(" ", "_")}.pdf";
                
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Document document = new Document(PageSize.A4);
                    PdfWriter.GetInstance(document, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    
                    document.Open();
                    
                    // Adicionar conteúdo ao PDF
                    Paragraph titulo = new Paragraph("FICHA DO CLIENTE", new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD));
                    titulo.Alignment = Element.ALIGN_CENTER;
                    titulo.SpacingAfter = 20;
                    document.Add(titulo);
                    
                    PdfPTable table = new PdfPTable(2);
                    table.WidthPercentage = 100;
                    table.SpacingAfter = 20;
                    
                    AdicionarCelula(table, "ID:", cliente.Id.ToString(), true);
                    AdicionarCelula(table, "Tipo Pessoa:", cliente.TipoPessoa == "F" ? "Física" : "Jurídica", true);
                    AdicionarCelula(table, "Nome/Razão Social:", cliente.Nome, true);
                    
                    if (cliente.TipoPessoa == "F")
                    {
                        AdicionarCelula(table, "CPF:", cliente.CpfCnpj, true);
                        AdicionarCelula(table, "RG:", cliente.RgIe, true);
                    }
                    else
                    {
                        AdicionarCelula(table, "CNPJ:", cliente.CpfCnpj, true);
                        AdicionarCelula(table, "IE:", cliente.RgIe, true);
                    }
                    
                    AdicionarCelula(table, "Telefone:", cliente.Telefone, true);
                    AdicionarCelula(table, "Email:", cliente.Email ?? "", true);
                    AdicionarCelula(table, "Endereço:", cliente.Endereco, true);
                    AdicionarCelula(table, "Cidade:", cliente.Cidade, true);
                    AdicionarCelula(table, "Estado:", cliente.Estado, true);
                    AdicionarCelula(table, "CEP:", cliente.Cep, true);
                    AdicionarCelula(table, "Limite de Crédito:", cliente.LimiteCredito.ToString("C"), true);
                    
                    if (!string.IsNullOrEmpty(cliente.Observacoes))
                    {
                        PdfPCell cell = new PdfPCell(new Phrase("Observações:", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
                        cell.Colspan = 2;
                        cell.BorderWidth = 0;
                        cell.PaddingBottom = 10;
                        table.AddCell(cell);
                        
                        PdfPCell obsCell = new PdfPCell(new Phrase(cliente.Observacoes));
                        obsCell.Colspan = 2;
                        obsCell.BorderWidth = 0;
                        table.AddCell(obsCell);
                    }
                    
                    document.Add(table);
                    document.Close();
                    
                    MessageBox.Show($"Ficha do cliente salva em: {saveFileDialog.FileName}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar PDF: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        public static void ImprimirListaClientes(List<Cliente> clientes)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Salvar Lista de Clientes";
                saveFileDialog.FileName = "Lista_Clientes.pdf";
                
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Document document = new Document(PageSize.A4.Rotate());
                    PdfWriter.GetInstance(document, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    
                    document.Open();
                    
                    // Adicionar conteúdo ao PDF
                    Paragraph titulo = new Paragraph("LISTA DE CLIENTES", new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD));
                    titulo.Alignment = Element.ALIGN_CENTER;
                    titulo.SpacingAfter = 20;
                    document.Add(titulo);
                    
                    PdfPTable table = new PdfPTable(6);
                    table.WidthPercentage = 100;
                    
                    // Cabeçalhos
                    AdicionarCelulaCabecalho(table, "Nome/Razão Social");
                    AdicionarCelulaCabecalho(table, "CPF/CNPJ");
                    AdicionarCelulaCabecalho(table, "Telefone");
                    AdicionarCelulaCabecalho(table, "Cidade");
                    AdicionarCelulaCabecalho(table, "Estado");
                    AdicionarCelulaCabecalho(table, "Limite de Crédito");
                    
                    // Dados
                    foreach (var cliente in clientes)
                    {
                        table.AddCell(cliente.Nome);
                        table.AddCell(cliente.CpfCnpj);
                        table.AddCell(cliente.Telefone);
                        table.AddCell(cliente.Cidade);
                        table.AddCell(cliente.Estado);
                        table.AddCell(cliente.LimiteCredito.ToString("C"));
                    }
                    
                    document.Add(table);
                    document.Close();
                    
                    MessageBox.Show($"Lista de clientes salva em: {saveFileDialog.FileName}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar PDF: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private static void AdicionarCelula(PdfPTable table, string label, string value, bool bordas)
        {
            PdfPCell cellLabel = new PdfPCell(new Phrase(label, new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            PdfPCell cellValue = new PdfPCell(new Phrase(value));
            
            if (!bordas)
            {
                cellLabel.BorderWidth = 0;
                cellValue.BorderWidth = 0;
            }
            
            cellLabel.Padding = 5;
            cellValue.Padding = 5;
            
            table.AddCell(cellLabel);
            table.AddCell(cellValue);
        }
        
        private static void AdicionarCelulaCabecalho(PdfPTable table, string texto)
        {
            PdfPCell cell = new PdfPCell(new Phrase(texto, new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.BackgroundColor = new BaseColor(200, 200, 200);
            cell.Padding = 5;
            table.AddCell(cell);
        }
    }
}