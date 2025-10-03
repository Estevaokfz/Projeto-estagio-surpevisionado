using GostinhoDeMae.Models;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;
using iTextSharp.text;
using iTextSharp.text.pdf;
using static LinqToDB.Reflection.Methods.LinqToDB.Insert;

namespace GostinhoDeMae
{
    public partial class FrmProdutosVendidos : Form
    {
        private ProdutoVendido produtoVendidoEmEdicao;

        public FrmProdutosVendidos()
        {
            InitializeComponent();
        }

        private void FrmProdutosVendidos_Load(object sender, EventArgs e)
        {
            cbProdutos.DataSource = AppServices.ProdutoRepo.ObterTodos();
            cbProdutos.DisplayMember = "Nome";
            cbProdutos.ValueMember = "IdProduto";

            CarregarVendas();
        }

        private void CarregarVendas()
        {
            dgvProdutosVendidos.DataSource = null;
            dgvProdutosVendidos.DataSource = AppServices.ProdutoVendidoRepo.ObterTodos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (cbProdutos.SelectedItem == null)
            {
                MessageBox.Show("Selecione um produto!");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out int qtd) || qtd <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida!");
                return;
            }

            var produto = (Produto)cbProdutos.SelectedItem;

            var venda = new ProdutoVendido
            {
                IdProduto = produto.IdProduto,
                Quantidade = qtd,
                DataVenda = dtpDataVenda.Value,
                PrecoUnitario = produto.Preco
            };

            if (produtoVendidoEmEdicao == null) // Novo
            {
                AppServices.ProdutoVendidoRepo.Adicionar(venda);
                MessageBox.Show("Venda registrada!");
            }
            else // Atualizar
            {
                venda.IdVenda = produtoVendidoEmEdicao.IdVenda;
                AppServices.ProdutoVendidoRepo.Atualizar(venda);
                produtoVendidoEmEdicao = null;
                MessageBox.Show("Venda atualizada!");
            }

            CarregarVendas();
            LimparCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProdutosVendidos.CurrentRow?.DataBoundItem is ProdutoVendido venda)
            {
                produtoVendidoEmEdicao = venda;
                cbProdutos.SelectedValue = venda.IdProduto;
                txtQuantidade.Text = venda.Quantidade.ToString();
                dtpDataVenda.Value = venda.DataVenda;
                txtPrecoUnitario.Text = venda.PrecoUnitario.ToString("F2");
                txtTotal.Text = venda.Total.ToString("F2");
            }
            else
            {
                MessageBox.Show("Selecione uma venda para editar!");
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (dgvProdutosVendidos.CurrentRow?.DataBoundItem is ProdutoVendido venda)
            {
                var confirm = MessageBox.Show("Tem certeza que deseja remover esta venda?", "Confirmação",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    AppServices.ProdutoVendidoRepo.Remover(venda.IdVenda);
                    CarregarVendas();
                    MessageBox.Show("Venda removida com sucesso!");
                }
            }
            else
            {
                MessageBox.Show("Selecione uma venda para remover!");
            }
        }

        private void cbProdutos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProdutos.SelectedItem is Produto prod)
            {
                txtPrecoUnitario.Text = prod.Preco.ToString("F2");
                AtualizarTotal();
            }
        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {
            AtualizarTotal();
        }

        private void AtualizarTotal()
        {
            if (decimal.TryParse(txtPrecoUnitario.Text, out decimal precoUnitario) &&
                int.TryParse(txtQuantidade.Text, out int quantidade))
            {
                decimal total = precoUnitario * quantidade;
                txtTotal.Text = total.ToString("F2");
            }
            else
            {
                txtTotal.Text = "0,00";
            }
        }
        private void txtPrecoUnitario_TextChanged(object sender, EventArgs e)
        {
            AtualizarTotal();
        }


        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var vendas = AppServices.ProdutoVendidoRepo.ObterTodos();

                using (var sfd = new SaveFileDialog { Filter = "Excel|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {



                        using (var package = new ExcelPackage())
                        {
                            var ws = package.Workbook.Worksheets.Add("Vendas");

                            // Cabeçalhos
                            ws.Cells[1, 1].Value = "IdVenda";
                            ws.Cells[1, 2].Value = "IdProduto";
                            ws.Cells[1, 3].Value = "Produto";
                            ws.Cells[1, 4].Value = "Quantidade";
                            ws.Cells[1, 5].Value = "Data da Venda";
                            ws.Cells[1, 6].Value = "Preço Unitário";
                            ws.Cells[1, 7].Value = "Total";

                            int row = 2;
                            foreach (var v in vendas)
                            {
                                ws.Cells[row, 1].Value = v.IdVenda;
                                ws.Cells[row, 2].Value = v.IdProduto;
                                ws.Cells[row, 3].Value = v.NomeProduto;
                                ws.Cells[row, 4].Value = v.Quantidade;
                                ws.Cells[row, 5].Value = v.DataVenda.ToString("dd/MM/yyyy");
                                ws.Cells[row, 6].Value = v.PrecoUnitario;
                                ws.Cells[row, 7].Value = v.Total;
                                row++;
                            }

                            // Ajusta largura automaticamente
                            ws.Cells.AutoFitColumns();

                            File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                        }


                        MessageBox.Show("Exportado para Excel com sucesso!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exportar Excel: " + ex.Message);
            }
        }


        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            try
            {
                var vendas = AppServices.ProdutoVendidoRepo.ObterTodos();

                using (var sfd = new SaveFileDialog { Filter = "PDF|*.pdf" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        using (var stream = new FileStream(sfd.FileName, FileMode.Create))
                        {
                            Document doc = new Document(PageSize.A4);
                            PdfWriter.GetInstance(doc, stream);
                            doc.Open(); // <-- abrir antes de adicionar

                            doc.Add(new Paragraph("Relatório de Vendas\n\n"));

                            var table = new PdfPTable(7);
                            table.AddCell("IdVenda");
                            table.AddCell("IdProduto");
                            table.AddCell("Produto");
                            table.AddCell("Quantidade");
                            table.AddCell("Data da Venda");
                            table.AddCell("Preço Unitário");
                            table.AddCell("Total");

                            foreach (var v in vendas)
                            {
                                table.AddCell(v.IdVenda.ToString());
                                table.AddCell(v.IdProduto.ToString());
                                table.AddCell(v.NomeProduto);
                                table.AddCell(v.Quantidade.ToString());
                                table.AddCell(v.DataVenda.ToString("dd/MM/yyyy"));
                                table.AddCell(v.PrecoUnitario.ToString("C"));
                                table.AddCell(v.Total.ToString("C"));
                            }

                            doc.Add(table);
                            doc.Close();
                            stream.Close();
                        }

                        MessageBox.Show("Exportado para PDF com sucesso!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exportar PDF: " + ex.Message);
            }
        }

        private void LimparCampos()
        {
            txtQuantidade.Text = "0";
            cbProdutos.SelectedIndex = -1;
            dtpDataVenda.Value = DateTime.Now;
            txtPrecoUnitario.Clear();
            txtTotal.Clear();
        }
    }
}
