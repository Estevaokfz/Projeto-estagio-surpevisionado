using GostinhoDeMae.Models;
using GostinhoDeMae.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GostinhoDeMae
{
    public partial class FrmCategorias : Form
    {
        private readonly ICategoriaRepository _categoriaRepo = AppServices.CategoriaRepo;
        private Categoria categoriaEmEdicao;

        public FrmCategorias()
        {
            InitializeComponent();
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            // Recomendo: no Designer, DataGridView -> SelectionMode = FullRowSelect, MultiSelect = false
            CarregarCategorias();
        }

        private void CarregarCategorias(int selecionarId = -1)
        {
            var lista = _categoriaRepo.ObterTodos();
            var bs = new BindingSource();
            bs.DataSource = lista;
            dgvCategorias.DataSource = bs;

            // Opcional: ajustar cabeçalhos / esconder colunas se necessário
            // dgvCategorias.Columns["IdCategoria"].HeaderText = "ID";
            // dgvCategorias.Columns["Nome"].HeaderText = "Nome";

            if (selecionarId > 0)
            {
                var item = lista.FirstOrDefault(c => c.IdCategoria == selecionarId);
                if (item != null)
                {
                    bs.Position = bs.IndexOf(item);
                }
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text))
                {
                    MessageBox.Show("Informe o nome da categoria!");
                    return;
                }

                var nome = txtNome.Text.Trim();
                var desc = txtDescricao.Text.Trim();

                if (categoriaEmEdicao == null) // novo
                {
                    var nova = new Categoria
                    {
                        Nome = nome,
                        Descricao = desc
                    };
                    _categoriaRepo.Adicionar(nova);
                    MessageBox.Show("Categoria adicionada com sucesso!");
                    // após inserir queremos selecionar o novo item: buscar último Id (simples)
                    var todas = _categoriaRepo.ObterTodos();
                    var ultimo = todas.OrderByDescending(c => c.IdCategoria).FirstOrDefault();
                    CarregarCategorias(ultimo?.IdCategoria ?? -1);
                }
                else // atualizar
                {
                    var atualizada = new Categoria
                    {
                        IdCategoria = categoriaEmEdicao.IdCategoria,
                        Nome = nome,
                        Descricao = desc
                    };

                    _categoriaRepo.Atualizar(atualizada);
                    MessageBox.Show("Categoria atualizada com sucesso!");
                    CarregarCategorias(atualizada.IdCategoria);
                    categoriaEmEdicao = null;
                }

                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar categoria: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Selecione uma categoria para editar!");
                return;
            }

            // tenta obter Id a partir do DataBoundItem (padrão quando binding com objetos)
            int id = -1;
            var bound = dgvCategorias.CurrentRow.DataBoundItem;
            if (bound is Categoria cObj)
            {
                id = cObj.IdCategoria;
            }
            else
            {
                // fallback se for DataRowView (não esperado aqui, mas por segurança)
                try { id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["IdCategoria"].Value); } catch { id = -1; }
            }

            if (id <= 0)
            {
                MessageBox.Show("Erro ao obter o ID da categoria selecionada.");
                return;
            }

            // buscar do repositório (garante dados atualizados)
            var categoria = _categoriaRepo.ObterPorId(id);
            if (categoria == null)
            {
                MessageBox.Show("Categoria não encontrada (pode ter sido removida).");
                CarregarCategorias();
                return;
            }

            categoriaEmEdicao = categoria;
            txtNome.Text = categoria.Nome;
            txtDescricao.Text = categoria.Descricao;
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow?.DataBoundItem is Categoria cat)
            {
                var confirm = MessageBox.Show("Tem certeza que deseja remover esta categoria?",
                    "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        _categoriaRepo.Remover(cat.IdCategoria);
                        MessageBox.Show("Categoria removida!");
                        CarregarCategorias();
                        LimparCampos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao remover categoria: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione uma categoria para remover!");
            }
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtDescricao.Clear();
            categoriaEmEdicao = null;
            dgvCategorias.ClearSelection();
        }

        // (Opcional) dupla clique na grid abre para edição
        private void dgvCategorias_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEditar_Click(sender, EventArgs.Empty);
        }

       
        
    }
}
