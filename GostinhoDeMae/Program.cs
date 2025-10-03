using System;
using System.Windows.Forms;
using GostinhoDeMae.Data;

namespace GostinhoDeMae
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // garante criação do arquivo e das tabelas
            DatabaseHelper.InitializeDatabase();

            // Removido TrySeedTestData(); para não cadastrar bolo/categoria automático

            Application.Run(new FrmHome());
        }
    }
}
