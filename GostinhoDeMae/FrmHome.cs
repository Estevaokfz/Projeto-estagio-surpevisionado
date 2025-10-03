using System;
using System.Windows.Forms;

namespace GostinhoDeMae
{
    public partial class FrmHome : Form
    {
        public FrmHome()
        {
            InitializeComponent();
        }

        private void FrmHome_Load(object sender, EventArgs e)
        {
            // opcional: mostrar alguma informação rápida no formulário,
            // por exemplo o caminho do DB (se quiser). Comentado por padrão.
            // lblInfo.Text = "DB: " + System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GostinhoDeMae.db");
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            // abre o form de categorias (bloqueante)
            using (var f = new FrmCategorias())
            {
                f.ShowDialog();
            }
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            // abre o form de produtos
            using (var f = new FrmProdutos())
            {
                f.ShowDialog();
            }
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            // abre o form de vendas/produtos vendidos
            using (var f = new FrmProdutosVendidos())
            {
                f.ShowDialog();
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
