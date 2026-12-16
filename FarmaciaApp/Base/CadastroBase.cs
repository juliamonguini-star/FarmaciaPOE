using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace FarmaciaApp.Base
{
    public partial class CadastroBase : MaterialForm
    {
        protected bool IsEditMode = false;

        public CadastroBase()
        {
            InitializeComponent();

            var seletorAbas = new MaterialTabSelector();

            seletorAbas.BaseTabControl = tabControlCadastro;
            seletorAbas.Dock = DockStyle.Top;
            seletorAbas.Height = 48;

            Controls.Add(seletorAbas);
            seletorAbas.SendToBack();
        }

        private void btnSalvar_Click(object sender, EventArgs e) => Salvar();
        private void btnNovo_Click(object sender, EventArgs e) => Novo();
        private void btnEditar_Click(object sender, EventArgs e) => Editar();
        private void tabPageConsulta_Enter(object sender, EventArgs e) => CarregaGrid();

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja cancelar?", "Cancelar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                LimpaCampos();
                tabControlCadastro.SelectedIndex = 1;
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridViewConsulta.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um registro!");
                return;
            }

            if (MessageBox.Show("Deseja excluir?", "Excluir",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Deletar((int)dataGridViewConsulta.SelectedRows[0].Cells["Id"].Value);
                CarregaGrid();
            }
        }

        protected virtual void CarregaGrid() { }
        protected virtual void Salvar() { }
        protected virtual void Deletar(int id) { }
        protected virtual void CarregarRegistro(DataGridViewRow row) { }

        protected virtual void Novo()
        {
            LimpaCampos();
            tabControlCadastro.SelectedIndex = 0;
        }

        protected virtual void Editar()
        {
            if (dataGridViewConsulta.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um registro!");
                return;
            }

            IsEditMode = true;
            CarregarRegistro(dataGridViewConsulta.SelectedRows[0]);
            tabControlCadastro.SelectedIndex = 0;
        }

        protected virtual void LimpaCampos()
        {
            IsEditMode = false;
            foreach (var control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit texto)
                    texto.Clear();
            }
        }

        private void materialTextBoxEdit1_Click(object sender, EventArgs e)
        {

        }
    }
}