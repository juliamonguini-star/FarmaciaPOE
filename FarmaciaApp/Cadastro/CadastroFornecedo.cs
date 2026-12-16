using System;
using System.Linq;
using System.Windows.Forms;
using FarmaciaApp.Base;
using FarmaciaDomain;
using FarmaciaService.Base;

namespace FarmaciaApp.Cadastro
{
    public partial class CadastroFornecedo : CadastroBase
    {
        private readonly IBaseService<Fornecedor> _service;

        private int idSelecionado;

        public CadastroFornecedo(
            IBaseService<Fornecedor> service)
        {
            _service = service;

            InitializeComponent();
        }

        // SALVAR FORNECEDOR

        protected override void Salvar()
        {
            try
            {
                var fornecedor = new Fornecedor
                {
                    Id = IsEditMode ? idSelecionado : 0,

                    RazaoSocial = txtRazaoSocial.Text.Trim(),

                    Cnpj = txtCnpj.Text.Trim(),

                    Telefone = txtTelefone.Text.Trim()
                };

                if (IsEditMode)
                {
                    _service.Update(fornecedor);
                }
                else
                {
                    _service.Create(fornecedor);
                }

                MessageBox.Show(
                    "Fornecedor salvo com sucesso!");

                IsEditMode = false;
                idSelecionado = 0;

                LimparFormulario();

                tabControlCadastro.SelectedIndex = 1;

                CarregaGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // CONSULTAR FORNECEDORES

        protected override void CarregaGrid()
        {
            try
            {
                dataGridViewConsulta.AutoGenerateColumns = true;

                dataGridViewConsulta.DataSource = _service
                    .ReadAll()
                    .OrderBy(f => f.RazaoSocial)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao consultar fornecedores: " +
                    ex.GetBaseException().Message);
            }
        }

        // CARREGAR REGISTRO PARA EDIÇÃO

        protected override void CarregarRegistro(
            DataGridViewRow row)
        {
            idSelecionado = Convert.ToInt32(
                row.Cells["Id"].Value);

            txtId.Text = idSelecionado.ToString();

            txtRazaoSocial.Text =
                row.Cells["RazaoSocial"].Value?.ToString() ?? "";

            txtCnpj.Text =
                row.Cells["Cnpj"].Value?.ToString() ?? "";

            txtTelefone.Text =
                row.Cells["Telefone"].Value?.ToString() ?? "";
        }

        // EXCLUIR FORNECEDOR

        protected override void Deletar(int id)
        {
            try
            {
                _service.Delete(id);

                MessageBox.Show(
                    "Fornecedor excluído com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // NOVO FORNECEDOR

        protected override void Novo()
        {
            base.Novo();

            idSelecionado = 0;

            LimparFormulario();
        }

        // LIMPAR CAMPOS

        private void LimparFormulario()
        {
            txtId.Clear();
            txtRazaoSocial.Clear();
            txtCnpj.Clear();
            txtTelefone.Clear();
        }
    }
}