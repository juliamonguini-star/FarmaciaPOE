using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using FarmaciaApp.Base;
using FarmaciaDomain;
using FarmaciaService;

namespace FarmaciaApp.Cadastro
{
    public partial class CadastroVenda : CadastroBase
    {
        private readonly VendaService _service;

        private readonly List<VendaItem> _itens = new();

        private readonly Dictionary<int, long>
            _quantidadesOriginais = new();

        private int idSelecionado;

        private readonly CultureInfo cultura =
            CultureInfo.GetCultureInfo("pt-BR");

        public CadastroVenda(VendaService service)
        {
            _service = service;

            InitializeComponent();

            cboPagamento.Items.Clear();

            cboPagamento.Items.AddRange(new object[]
            {
                "Dinheiro",
                "Pix",
                "Cartão de débito",
                "Cartão de crédito"
            });

            cboPagamento.SelectedIndex = -1;

            dataGridView1.ReadOnly = true;

            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.MultiSelect = false;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            btnAdicionarItem.Click += (s, e) => AdicionarItem();

            btnRemoverItem.Click += (s, e) => RemoverItem();

            cboLote.DropDown += (s, e) => CarregarLotes();

            Load += (s, e) =>
            {
                CarregarLotes();
                AtualizarItens();
            };
        }

        // OPÇÕES DO COMBOBOX DE LOTES

        private class OpcaoLote
        {
            public Lote Lote { get; set; } = null!;

            public int Id => Lote.Id;

            public string Descricao =>
                $"{Lote.MedicamentoLote?.NomeMed} - " +
                $"Lote: {Lote.NumeroLote} - " +
                $"Estoque: {Lote.Quantidade}";
        }

        // CARREGAR LOTES

        private void CarregarLotes()
        {
            try
            {
                int? selecionado =
                    cboLote.SelectedValue is int id
                    ? id : null;

                var lotes = _service.ListarLotes()
                    .Where(x =>
                        x.DataValidade.Date >= DateTime.Today &&
                        (x.Quantidade > 0 ||
                         _quantidadesOriginais.ContainsKey(x.Id)))
                    .Select(x => new OpcaoLote
                    {
                        Lote = x
                    })
                    .ToList();

                cboLote.DataSource = null;

                cboLote.DisplayMember = "Descricao";

                cboLote.ValueMember = "Id";

                cboLote.DataSource = lotes;

                cboLote.SelectedIndex = -1;

                if (selecionado.HasValue)
                {
                    cboLote.SelectedValue = selecionado.Value;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // ADICIONAR ITEM

        private void AdicionarItem()
        {
            try
            {
                if (cboLote.SelectedItem is not OpcaoLote opcao)
                {
                    MessageBox.Show("Selecione um lote!");
                    return;
                }

                if (!int.TryParse(
                    txtQuantidade.Text, out int quantidade)
                    || quantidade <= 0)
                {
                    MessageBox.Show("Informe uma quantidade válida!");
                    return;
                }

                var lote = opcao.Lote;

                if (lote.DataValidade.Date < DateTime.Today)
                {
                    MessageBox.Show("Este lote está vencido!");
                    return;
                }

                long quantidadeAdicionada = _itens
                    .Where(x => x.LoteVendaItem.Id == lote.Id)
                    .Sum(x => (long)x.Quantidade);

                _quantidadesOriginais.TryGetValue(
                    lote.Id, out long quantidadeOriginal);

                long disponivel =
                    lote.Quantidade + quantidadeOriginal;

                if (quantidadeAdicionada + quantidade > disponivel)
                {
                    MessageBox.Show("Estoque insuficiente!");
                    return;
                }

                _itens.Add(new VendaItem
                {
                    LoteVendaItem = lote,

                    Quantidade = quantidade,

                    PrecoUnitario = lote.PrecoUnitario,

                    Desconto = 0
                });

                txtQuantidade.Clear();

                AtualizarItens();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // REMOVER ITEM

        private void RemoverItem()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um item!");
                return;
            }

            int indice = Convert.ToInt32(
                dataGridView1.SelectedRows[0]
                    .Cells["Indice"].Value);

            if (indice >= 0 && indice < _itens.Count)
            {
                _itens.RemoveAt(indice);

                AtualizarItens();
            }
        }

        // ATUALIZAR TABELA DE ITENS E TOTAL

        private void AtualizarItens()
        {
            dataGridView1.DataSource = null;

            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.DataSource = _itens
                .Select((x, indice) => new
                {
                    Indice = indice,

                    Medicamento =
                        x.LoteVendaItem.MedicamentoLote?.NomeMed,

                    Lote = x.LoteVendaItem.NumeroLote,

                    x.Quantidade,

                    x.PrecoUnitario,

                    Subtotal = x.Quantidade * x.PrecoUnitario
                })
                .ToList();

            if (dataGridView1.Columns.Contains("Indice"))
            {
                dataGridView1.Columns["Indice"].Visible = false;
            }

            decimal total = _itens.Sum(
                x => x.Quantidade * x.PrecoUnitario);

            lblTotal.Text = "Total: " +
                total.ToString("C2", cultura);
        }

        // SALVAR VENDA

        protected override void Salvar()
        {
            try
            {
                if (cboPagamento.SelectedItem is not string pagamento)
                {
                    MessageBox.Show(
                        "Selecione a forma de pagamento!");
                    return;
                }

                if (_itens.Count == 0)
                {
                    MessageBox.Show(
                        "Adicione pelo menos um item à venda!");
                    return;
                }

                _service.Salvar(
                    IsEditMode ? idSelecionado : 0,

                    dtpData.Value,

                    txtDocumento.Text.Trim(),

                    pagamento,

                    _itens);

                MessageBox.Show(
                    "Venda registrada com sucesso!");

                LimpaCampos();

                tabControlCadastro.SelectedIndex = 1;

                CarregaGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);

                CarregarLotes();
            }
        }

        // CONSULTAR VENDAS

        protected override void CarregaGrid()
        {
            try
            {
                var vendas = _service.ListarVendas()
                    .Select(x => new
                    {
                        x.Id,

                        x.DataVenda,

                        x.Documento,

                        x.FormaPagamento,

                        x.ValorTotal
                    })
                    .ToList();

                dataGridViewConsulta.AutoGenerateColumns = true;

                dataGridViewConsulta.DataSource = vendas;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // CARREGAR VENDA PARA EDIÇÃO

        protected override void CarregarRegistro(
            DataGridViewRow row)
        {
            try
            {
                int id = Convert.ToInt32(
                    row.Cells["Id"].Value);

                var venda = _service.ListarVendas()
                    .FirstOrDefault(x => x.Id == id);

                if (venda == null)
                {
                    throw new Exception("Venda não encontrada!");
                }

                idSelecionado = venda.Id;

                txtId.Text = venda.Id.ToString();

                dtpData.Value = venda.DataVenda;

                txtDocumento.Text = venda.Documento;

                if (!cboPagamento.Items.Contains(venda.FormaPagamento))
                {
                    cboPagamento.Items.Add(venda.FormaPagamento);
                }

                cboPagamento.SelectedItem = venda.FormaPagamento;

                _itens.Clear();

                _itens.AddRange(venda.VendaItens);

                _quantidadesOriginais.Clear();

                foreach (var grupo in _itens.GroupBy(
                    x => x.LoteVendaItem.Id))
                {
                    _quantidadesOriginais[grupo.Key] =
                        grupo.Sum(x => (long)x.Quantidade);
                }

                CarregarLotes();

                AtualizarItens();
            }
            catch (Exception ex)
            {
                LimpaCampos();

                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // EXCLUIR VENDA E DEVOLVER ESTOQUE

        protected override void Deletar(int id)
        {
            try
            {
                _service.Excluir(id);

                MessageBox.Show(
                    "Venda excluída e estoque devolvido!");

                CarregarLotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.GetBaseException().Message);
            }
        }

        // LIMPAR FORMULÁRIO

        protected override void LimpaCampos()
        {
            base.LimpaCampos();

            idSelecionado = 0;

            dtpData.Value = DateTime.Today;

            cboPagamento.SelectedIndex = -1;

            _itens.Clear();

            _quantidadesOriginais.Clear();

            CarregarLotes();

            cboLote.SelectedIndex = -1;

            AtualizarItens();
        }
    }
}