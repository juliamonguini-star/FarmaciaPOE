using System;
using System.Linq;
using System.Globalization;
using System.Windows.Forms;
using FarmaciaApp.Base;
using FarmaciaDomain;
using FarmaciaService.Base;

namespace FarmaciaApp.Cadastro
{
    public partial class cadastrodeLote : CadastroBase
    {
        private readonly IBaseService<Lote> _service;

        private readonly IBaseService<Medicamento> _medicamentoService;

        private readonly IBaseService<Fornecedor> _fornecedorService;

        private int idSelecionado;

        public cadastrodeLote(
            IBaseService<Lote> service,
            IBaseService<Medicamento> medicamentoService,
            IBaseService<Fornecedor> fornecedorService)
        {
            _service = service;
            _medicamentoService = medicamentoService;
            _fornecedorService = fornecedorService;

            InitializeComponent();

            Load += (sender, e) => CarregarCombos();

            cboMedicamentos.DropDown +=
                (sender, e) => CarregarCombos();

            cboFornecedo.DropDown +=
                (sender, e) => CarregarCombos();
        }

        // CARREGAR MEDICAMENTOS E FORNECEDORES

        private void CarregarCombos()
        {
            try
            {
                int? medicamentoId =
                    cboMedicamentos.SelectedValue is int m
                    ? m : null;

                int? fornecedorId =
                    cboFornecedo.SelectedValue is int f
                    ? f : null;

                cboMedicamentos.DataSource = null;

                cboMedicamentos.DisplayMember = "NomeMed";
                cboMedicamentos.ValueMember = "Id";

                cboMedicamentos.DataSource = _medicamentoService
                    .ReadAll()
                    .OrderBy(x => x.NomeMed)
                    .ToList();

                cboFornecedo.DataSource = null;

                cboFornecedo.DisplayMember = "RazaoSocial";
                cboFornecedo.ValueMember = "Id";

                cboFornecedo.DataSource = _fornecedorService
                    .ReadAll()
                    .OrderBy(x => x.RazaoSocial)
                    .ToList();

                cboMedicamentos.SelectedIndex = -1;
                cboFornecedo.SelectedIndex = -1;

                if (medicamentoId.HasValue)
                {
                    cboMedicamentos.SelectedValue =
                        medicamentoId.Value;
                }

                if (fornecedorId.HasValue)
                {
                    cboFornecedo.SelectedValue =
                        fornecedorId.Value;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // SALVAR LOTE

        protected override void Salvar()
        {
            try
            {
                if (cboMedicamentos.SelectedValue is not int medicamentoId)
                {
                    MessageBox.Show("Selecione um medicamento!");
                    return;
                }

                if (cboFornecedo.SelectedValue is not int fornecedorId)
                {
                    MessageBox.Show("Selecione um fornecedor!");
                    return;
                }

                if (!int.TryParse(
                    txtQuantidade.Text, out int quantidade))
                {
                    MessageBox.Show("Informe uma quantidade válida!");
                    return;
                }

                if (!decimal.TryParse(
                    txtPreco.Text.Trim(),
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.GetCultureInfo("pt-BR"),
                    out decimal preco))
                {
                    MessageBox.Show("Informe um preço válido, como 12,50!");
                    return;
                }

                if (preco > 99999999.99m ||
                    decimal.Round(preco, 2) != preco)
                {
                    MessageBox.Show("Informe um preço com até duas casas decimais!");
                    return;
                }

                var lote = new Lote
                {
                    Id = IsEditMode ? idSelecionado : 0,

                    NumeroLote = txtNumeroLote.Text.Trim(),

                    DataValidade = dtpValidade.Value.Date,

                    Quantidade = quantidade,

                    PrecoUnitario = preco,

                    MedicamentoId = medicamentoId,

                    FornecedorId = fornecedorId
                };

                if (IsEditMode)
                {
                    _service.Update(lote);
                }
                else
                {
                    _service.Create(lote);
                }

                MessageBox.Show("Lote salvo com sucesso!");

                LimpaCampos();

                tabControlCadastro.SelectedIndex = 1;

                CarregaGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // CONSULTAR LOTES

        protected override void CarregaGrid()
        {
            try
            {
                var medicamentos = _medicamentoService
                    .ReadAll()
                    .ToDictionary(x => x.Id, x => x.NomeMed);

                var fornecedores = _fornecedorService
                    .ReadAll()
                    .ToDictionary(x => x.Id, x => x.RazaoSocial);

                var lotes = _service.ReadAll()
                    .Select(x => new
                    {
                        x.Id,

                        x.NumeroLote,

                        x.DataValidade,

                        x.Quantidade,

                        x.PrecoUnitario,

                        Medicamento =
                            medicamentos.TryGetValue(
                                x.MedicamentoId, out var med)
                            ? med : "Não encontrado",

                        Fornecedor =
                            fornecedores.TryGetValue(
                                x.FornecedorId, out var forn)
                            ? forn : "Não encontrado",

                        x.MedicamentoId,

                        x.FornecedorId
                    })
                    .ToList();

                dataGridViewConsulta.AutoGenerateColumns = true;
                dataGridViewConsulta.DataSource = lotes;

                if (dataGridViewConsulta.Columns.Contains("MedicamentoId"))
                {
                    dataGridViewConsulta
                        .Columns["MedicamentoId"].Visible = false;
                }

                if (dataGridViewConsulta.Columns.Contains("FornecedorId"))
                {
                    dataGridViewConsulta
                        .Columns["FornecedorId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // EDITAR LOTE

        protected override void CarregarRegistro(
            DataGridViewRow row)
        {
            idSelecionado = Convert.ToInt32(
                row.Cells["Id"].Value);

            txtId.Text = idSelecionado.ToString();

            txtNumeroLote.Text =
                row.Cells["NumeroLote"].Value?.ToString() ?? "";

            dtpValidade.Value = Convert.ToDateTime(
                row.Cells["DataValidade"].Value);

            txtQuantidade.Text =
                row.Cells["Quantidade"].Value?.ToString() ?? "";

            txtPreco.Text = Convert.ToDecimal(
                row.Cells["PrecoUnitario"].Value)
                .ToString("F2", CultureInfo.GetCultureInfo("pt-BR"));

            CarregarCombos();

            cboMedicamentos.SelectedValue = Convert.ToInt32(
                row.Cells["MedicamentoId"].Value);

            cboFornecedo.SelectedValue = Convert.ToInt32(
                row.Cells["FornecedorId"].Value);
        }

        // EXCLUIR LOTE

        protected override void Deletar(int id)
        {
            try
            {
                _service.Delete(id);

                MessageBox.Show("Lote excluído com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // LIMPAR CAMPOS

        protected override void LimpaCampos()
        {
            base.LimpaCampos();

            idSelecionado = 0;

            dtpValidade.Value = DateTime.Today;

            cboMedicamentos.SelectedIndex = -1;

            cboFornecedo.SelectedIndex = -1;
        }
    }
}