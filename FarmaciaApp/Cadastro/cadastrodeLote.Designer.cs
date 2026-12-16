namespace FarmaciaApp.Cadastro
{
    partial class cadastrodeLote
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtNumeroLote = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            materialLabel1 = new ReaLTaiizor.Controls.MaterialLabel();
            dtpValidade = new DateTimePicker();
            cboMedicamentos = new ReaLTaiizor.Controls.MaterialComboBox();
            cboFornecedo = new ReaLTaiizor.Controls.MaterialComboBox();
            txtQuantidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtPreco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtQuantia = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtValor = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            tabControlCadastro.Size = new Size(794, 369);
            tabPageCadastro.Controls.Add(txtNumeroLote);
            tabPageCadastro.Controls.Add(materialLabel1);
            tabPageCadastro.Controls.Add(dtpValidade);
            tabPageCadastro.Controls.Add(cboMedicamentos);
            tabPageCadastro.Controls.Add(cboFornecedo);
            tabPageCadastro.Controls.Add(txtQuantidade);
            tabPageCadastro.Controls.Add(txtPreco);
            tabPageCadastro.Controls.Add(txtQuantia);
            tabPageCadastro.Controls.Add(txtValor);
            tabPageCadastro.Size = new Size(786, 336);
            // txtNumeroLote
            txtNumeroLote.AnimateReadOnly = false;
            txtNumeroLote.Depth = 0;
            txtNumeroLote.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNumeroLote.Hint = "Número do lote";
            txtNumeroLote.LeadingIcon = null;
            txtNumeroLote.Location = new Point(135, 8);
            txtNumeroLote.MaxLength = 32767;
            txtNumeroLote.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNumeroLote.Name = "txtNumeroLote";
            txtNumeroLote.Size = new Size(345, 60);
            txtNumeroLote.TabIndex = 1;
            txtNumeroLote.TrailingIcon = null;
            // materialLabel1
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(501, 8);
            materialLabel1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Text = "Validade";
            // dtpValidade
            dtpValidade.Format = DateTimePickerFormat.Short;
            dtpValidade.Location = new Point(501, 34);
            dtpValidade.Name = "dtpValidade";
            dtpValidade.Size = new Size(270, 27);
            dtpValidade.TabIndex = 2;
            // cboMedicamentos
            cboMedicamentos.AutoResize = false;
            cboMedicamentos.BackColor = Color.FromArgb(255, 255, 255);
            cboMedicamentos.Depth = 0;
            cboMedicamentos.DrawMode = DrawMode.OwnerDrawVariable;
            cboMedicamentos.DropDownHeight = 218;
            cboMedicamentos.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMedicamentos.DropDownWidth = 370;
            cboMedicamentos.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboMedicamentos.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboMedicamentos.FormattingEnabled = true;
            cboMedicamentos.Hint = "Medicamento";
            cboMedicamentos.IntegralHeight = false;
            cboMedicamentos.ItemHeight = 43;
            cboMedicamentos.Location = new Point(15, 80);
            cboMedicamentos.MaxDropDownItems = 4;
            cboMedicamentos.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboMedicamentos.Name = "cboMedicamentos";
            cboMedicamentos.Size = new Size(370, 49);
            cboMedicamentos.StartIndex = 0;
            cboMedicamentos.TabIndex = 3;
            // cboFornecedo
            cboFornecedo.AutoResize = false;
            cboFornecedo.BackColor = Color.FromArgb(255, 255, 255);
            cboFornecedo.Depth = 0;
            cboFornecedo.DrawMode = DrawMode.OwnerDrawVariable;
            cboFornecedo.DropDownHeight = 218;
            cboFornecedo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFornecedo.DropDownWidth = 370;
            cboFornecedo.Font = new Font("Roboto Medium", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboFornecedo.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboFornecedo.FormattingEnabled = true;
            cboFornecedo.Hint = "Fornecedor";
            cboFornecedo.IntegralHeight = false;
            cboFornecedo.ItemHeight = 43;
            cboFornecedo.Location = new Point(401, 80);
            cboFornecedo.MaxDropDownItems = 4;
            cboFornecedo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboFornecedo.Name = "cboFornecedo";
            cboFornecedo.Size = new Size(370, 49);
            cboFornecedo.StartIndex = 0;
            cboFornecedo.TabIndex = 4;
            // txtQuantidade
            txtQuantidade.AnimateReadOnly = false;
            txtQuantidade.Depth = 0;
            txtQuantidade.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtQuantidade.Hint = "Quantidade";
            txtQuantidade.LeadingIcon = null;
            txtQuantidade.Location = new Point(15, 145);
            txtQuantidade.MaxLength = 32767;
            txtQuantidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(370, 60);
            txtQuantidade.TabIndex = 5;
            txtQuantidade.TrailingIcon = null;
            // txtPreco
            txtPreco.AnimateReadOnly = false;
            txtPreco.Depth = 0;
            txtPreco.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPreco.Hint = "Preço unitário";
            txtPreco.LeadingIcon = null;
            txtPreco.Location = new Point(401, 145);
            txtPreco.MaxLength = 32767;
            txtPreco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(370, 60);
            txtPreco.TabIndex = 6;
            txtPreco.TrailingIcon = null;
            // txtQuantia
            txtQuantia.AnimateReadOnly = false;
            txtQuantia.Depth = 0;
            txtQuantia.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtQuantia.Hint = "Quantidade";
            txtQuantia.LeadingIcon = null;
            txtQuantia.Location = new Point(15, 215);
            txtQuantia.MaxLength = 32767;
            txtQuantia.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtQuantia.Name = "txtQuantia";
            txtQuantia.Size = new Size(370, 60);
            txtQuantia.TabIndex = 7;
            txtQuantia.TrailingIcon = null;
            txtQuantia.Visible = false;
            // txtValor
            txtValor.AnimateReadOnly = false;
            txtValor.Depth = 0;
            txtValor.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValor.Hint = "Preço";
            txtValor.LeadingIcon = null;
            txtValor.Location = new Point(401, 215);
            txtValor.MaxLength = 32767;
            txtValor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(370, 60);
            txtValor.TabIndex = 8;
            txtValor.TrailingIcon = null;
            txtValor.Visible = false;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "cadastrodeLote";
            Text = "Cadastro de Lotes";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNumeroLote;
        private ReaLTaiizor.Controls.MaterialLabel materialLabel1;
        private DateTimePicker dtpValidade;
        private ReaLTaiizor.Controls.MaterialComboBox cboMedicamentos;
        private ReaLTaiizor.Controls.MaterialComboBox cboFornecedo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtQuantidade;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtPreco;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtQuantia;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValor;
    }
}
