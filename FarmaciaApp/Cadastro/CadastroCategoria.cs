using FarmaciaApp.Base;
using FarmaciaDomain;
using FarmaciaService.Base;

namespace FarmaciaApp.Cadastro
{
    public partial class CadastroCategoria : CadastroBase
    {
        private readonly IBaseService<Categoria> _service;
        private int idSelecionado;

        public CadastroCategoria(IBaseService<Categoria> service)
        {
            _service = service;
            InitializeComponent();
        }

        protected override void Salvar()
        {
            try
            {
                var categoria = IsEditMode
                    ? _service.ReadById(idSelecionado)!
                    : new Categoria();

               categoria.NomeCat = txtNome.Text.Trim();

                if (IsEditMode)
                    _service.Update(categoria);
                else
                    _service.Create(categoria);

                MessageBox.Show("Categoria salva!");
                IsEditMode = false;
              txtNome.Clear();
                tabControlCadastro.SelectedIndex = 1;
                CarregaGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _service.ReadAll().ToList();
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            idSelecionado = (int)row.Cells["Id"].Value;
           txtNome.Text = row.Cells["NomeCat"].Value?.ToString() ?? "";
        }

        protected override void Deletar(int id)
        {
            try
            {
                _service.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }
    }
}