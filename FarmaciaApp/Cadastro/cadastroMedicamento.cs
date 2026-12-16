using System;
using System.Linq;
using System.Windows.Forms;
using FarmaciaApp.Base;
using FarmaciaDomain;
using FarmaciaService.Base;

namespace FarmaciaApp.Cadastro
{
    public partial class cadastroMedicamento : CadastroBase
    {
        private readonly IBaseService<Medicamento> _service;

        private readonly IBaseService<Categoria> _categoriaService;

        private int idSelecionado;

        public cadastroMedicamento(
            IBaseService<Medicamento> service,
            IBaseService<Categoria> categoriaService)
        {
            _service = service;
            _categoriaService = categoriaService;

            InitializeComponent();

            Load += (sender, e) => CarregarCategorias();

            cboCategoria.DropDown += (sender, e) =>
                CarregarCategorias();
        }

        // CARREGAR CATEGORIAS

        private void CarregarCategorias()
        {
            try
            {
                int? categoriaSelecionada =
                    cboCategoria.SelectedValue is int id
                    ? id : null;

                cboCategoria.DataSource = null;

                cboCategoria.DisplayMember = "NomeCat";
                cboCategoria.ValueMember = "Id";

                cboCategoria.DataSource = _categoriaService
                    .ReadAll()
                    .OrderBy(c => c.NomeCat)
                    .ToList();

                cboCategoria.SelectedIndex = -1;

                if (categoriaSelecionada.HasValue)
                {
                    cboCategoria.SelectedValue =
                        categoriaSelecionada.Value;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar categorias: " +
                    ex.GetBaseException().Message);
            }
        }

        // SALVAR MEDICAMENTO

        protected override void Salvar()
        {
            try
            {
                if (cboCategoria.SelectedValue is not int categoriaId)
                {
                    MessageBox.Show("Selecione uma categoria!");
                    return;
                }

                var medicamento = new Medicamento
                {
                    Id = IsEditMode ? idSelecionado : 0,

                    NomeMed = txtNome.Text.Trim(),

                    PrincipioAtivo = txtPrincipioAtivo.Text.Trim(),

                    TipoVenda = txtTipoVenda.Text.Trim(),

                    RequerReceita = chkReceita.Checked,

                    CategoriaId = categoriaId
                };

                if (IsEditMode)
                {
                    _service.Update(medicamento);
                }
                else
                {
                    _service.Create(medicamento);
                }

                MessageBox.Show(
                    "Medicamento salvo com sucesso!");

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

        // CONSULTAR MEDICAMENTOS

        protected override void CarregaGrid()
        {
            try
            {
                var categorias = _categoriaService
                    .ReadAll()
                    .ToDictionary(c => c.Id, c => c.NomeCat);

                var medicamentos = _service.ReadAll()
                    .Select(m => new
                    {
                        m.Id,
                        m.NomeMed,
                        m.PrincipioAtivo,
                        m.TipoVenda,
                        m.RequerReceita,
                        m.CategoriaId,

                        Categoria = categorias.TryGetValue(
                            m.CategoriaId, out var nome)
                            ? nome
                            : "Não encontrada"
                    })
                    .ToList();

                dataGridViewConsulta.AutoGenerateColumns = true;

                dataGridViewConsulta.DataSource = medicamentos;

                if (dataGridViewConsulta.Columns.Contains("CategoriaId"))
                {
                    dataGridViewConsulta
                        .Columns["CategoriaId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao consultar medicamentos: " +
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

            txtNome.Text =
                row.Cells["NomeMed"].Value?.ToString() ?? "";

            txtPrincipioAtivo.Text =
                row.Cells["PrincipioAtivo"].Value?.ToString() ?? "";

            txtTipoVenda.Text =
                row.Cells["TipoVenda"].Value?.ToString() ?? "";

            chkReceita.Checked = Convert.ToBoolean(
                row.Cells["RequerReceita"].Value);

            CarregarCategorias();

            cboCategoria.SelectedValue = Convert.ToInt32(
                row.Cells["CategoriaId"].Value);
        }

        // EXCLUIR MEDICAMENTO

        protected override void Deletar(int id)
        {
            try
            {
                _service.Delete(id);

                MessageBox.Show(
                    "Medicamento excluído com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // NOVO MEDICAMENTO

        protected override void Novo()
        {
            base.Novo();

            idSelecionado = 0;

            CarregarCategorias();

            LimparFormulario();
        }

        // LIMPAR CAMPOS

        private void LimparFormulario()
        {
            txtId.Clear();
            txtNome.Clear();
            txtPrincipioAtivo.Clear();
            txtTipoVenda.Clear();

            chkReceita.Checked = false;

            cboCategoria.SelectedIndex = -1;
        }
    }
}