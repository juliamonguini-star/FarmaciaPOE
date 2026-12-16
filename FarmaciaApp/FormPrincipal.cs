using System;
using System.Windows.Forms;
using ReaLTaiizor.Forms;

namespace FarmaciaApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        // ABRIR FORMULÁRIOS

        private void Abrir(Form tela)
        {
            tela.MdiParent = this;
            tela.Show();
        }

        // CADASTRO DE FORNECEDORES

        private void fornecedorToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            var tela = (Form)Infra.ConfigureDI.ServiceProvider!
                .GetService(typeof(Cadastro.CadastroFornecedo))!;

            Abrir(tela);
        }

        // CADASTRO DE CATEGORIAS

        private void categoriaToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            var tela = (Form)Infra.ConfigureDI.ServiceProvider!
                .GetService(typeof(Cadastro.CadastroCategoria))!;

            Abrir(tela);
        }

        // CADASTRO DE MEDICAMENTOS

        private void medicamentoToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            var tela = (Form)Infra.ConfigureDI.ServiceProvider!
                .GetService(typeof(Cadastro.cadastroMedicamento))!;

            Abrir(tela);
        }

        // CADASTRO DE LOTES

        private void loteToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            var tela = (Form)Infra.ConfigureDI.ServiceProvider!
                .GetService(typeof(Cadastro.cadastrodeLote))!;

            Abrir(tela);
        }

        // REGISTRO DE VENDAS

        private void novaVendaToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            var tela = (Form)Infra.ConfigureDI.ServiceProvider!
                .GetService(typeof(Cadastro.CadastroVenda))!;

            Abrir(tela);
        }
    }
}