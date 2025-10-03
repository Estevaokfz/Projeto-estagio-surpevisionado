using GostinhoDeMae.Models;
using System;
using System.Windows.Forms;

namespace GostinhoDeMae
{
    public partial class FrmProdutos : Form
    {
        private Produto produtoEmEdicao; // mantém o produto que está sendo editado

        public FrmProdutos()
        {
            InitializeComponent();
        }

        private void FrmProdutos_Load(object sender, EventArgs e)
        {
            // Carregar categorias no ComboBox
            cbCategorias.DataSource = AppServices.CategoriaRepo.ObterTodos();
            cbCategorias.DisplayMember = "Nome";
            cbCategorias.ValueMember = "IdCategoria";

            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            dgvProdutos.DataSource = null;
            dgvProdutos.DataSource = AppServices.ProdutoRepo.ObterTodos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // 🔹 Validações
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome do produto é obrigatório!");
                return;
            }

            if (!decimal.TryParse(txtPreco.Text, out decimal preco) || preco <= 0)
            {
                MessageBox.Show("Informe um preço válido!");
                return;
            }

            if (cbCategorias.SelectedItem == null)
            {
                MessageBox.Show("Selecione uma categoria!");
                return;
            }

            // 🔹 Criar ou atualizar produto
            var produto = new Produto
            {
                Nome = txtNome.Text,
                Preco = preco,
                IdCategoria = ((Categoria)cbCategorias.SelectedItem).IdCategoria,
                Descricao = txtDescricao.Text
            };

            if (produtoEmEdicao == null) // Novo
            {
                AppServices.ProdutoRepo.Adicionar(produto);
                MessageBox.Show("Produto cadastrado com sucesso!");
            }
            else // Atualizar
            {
                produto.IdProduto = produtoEmEdicao.IdProduto;
                AppServices.ProdutoRepo.Atualizar(produto);
                produtoEmEdicao = null;
                MessageBox.Show("Produto atualizado com sucesso!");
            }

            CarregarProdutos();
            LimparCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProdutos.CurrentRow?.DataBoundItem is Produto produto)
            {
                produtoEmEdicao = produto;

                txtNome.Text = produto.Nome;
                txtPreco.Text = produto.Preco.ToString();
                txtDescricao.Text = produto.Descricao;
                cbCategorias.SelectedValue = produto.IdCategoria;
            }
            else
            {
                MessageBox.Show("Selecione um produto para editar!");
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (dgvProdutos.CurrentRow?.DataBoundItem is Produto produto)
            {
                var confirm = MessageBox.Show(
                    "Tem certeza que deseja remover este produto?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    AppServices.ProdutoRepo.Remover(produto.IdProduto);
                    CarregarProdutos();
                    MessageBox.Show("Produto removido com sucesso!");
                }
            }
            else
            {
                MessageBox.Show("Selecione um produto para remover!");
            }
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtPreco.Clear();
            txtDescricao.Clear();
            cbCategorias.SelectedIndex = -1;
        }

        private void btnProdAdicionar_Click(object sender, EventArgs e)
        {

        }
    }
}

