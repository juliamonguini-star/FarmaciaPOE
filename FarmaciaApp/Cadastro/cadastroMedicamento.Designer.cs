namespace FarmaciaApp.Cadastro
{
    partial class cadastroMedicamento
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtPrincipioAtivo = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtTipoVenda = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboCategoria = new ReaLTaiizor.Controls.MaterialComboBox();
            chkReceita = new ReaLTaiizor.Controls.MaterialCheckBox();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Size = new Size(794, 321);
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Controls.Add(txtPrincipioAtivo);
            tabPageCadastro.Controls.Add(txtTipoVenda);
            tabPageCadastro.Controls.Add(cboCategoria);
            tabPageCadastro.Controls.Add(chkReceita);
            tabPageCadastro.Size = new Size(786, 288);
            tabPageCadastro.Controls.SetChildIndex(chkReceita, 0);
            tabPageCadastro.Controls.SetChildIndex(cboCategoria, 0);
            tabPageCadastro.Controls.SetChildIndex(txtTipoVenda, 0);
            tabPageCadastro.Controls.SetChildIndex(txtPrincipioAtivo, 0);
            tabPageCadastro.Controls.SetChildIndex(txtNome, 0);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            // 
            // txtNome
            // 
            txtNome.AnimateReadOnly = false;
            txtNome.AutoCompleteMode = AutoCompleteMode.None;
            txtNome.AutoCompleteSource = AutoCompleteSource.None;
            txtNome.BackgroundImageLayout = ImageLayout.None;
            txtNome.CharacterCasing = CharacterCasing.Normal;
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.HideSelection = true;
            txtNome.Hint = "Nome do medicamento";
            txtNome.LeadingIcon = null;
            txtNome.Location = new Point(15, 75);
            txtNome.MaxLength = 32767;
            txtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNome.Name = "txtNome";
            txtNome.PasswordChar = '\0';
            txtNome.PrefixSuffixText = null;
            txtNome.ReadOnly = false;
            txtNome.RightToLeft = RightToLeft.No;
            txtNome.SelectedText = "";
            txtNome.SelectionLength = 0;
            txtNome.SelectionStart = 0;
            txtNome.ShortcutsEnabled = true;
            txtNome.Size = new Size(756, 60);
            txtNome.TabIndex = 1;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // txtPrincipioAtivo
            // 
            txtPrincipioAtivo.AnimateReadOnly = false;
            txtPrincipioAtivo.AutoCompleteMode = AutoCompleteMode.None;
            txtPrincipioAtivo.AutoCompleteSource = AutoCompleteSource.None;
            txtPrincipioAtivo.BackgroundImageLayout = ImageLayout.None;
            txtPrincipioAtivo.CharacterCasing = CharacterCasing.Normal;
            txtPrincipioAtivo.Depth = 0;
            txtPrincipioAtivo.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPrincipioAtivo.HideSelection = true;
            txtPrincipioAtivo.Hint = "Princípio ativo";
            txtPrincipioAtivo.LeadingIcon = null;
            txtPrincipioAtivo.Location = new Point(15, 145);
            txtPrincipioAtivo.MaxLength = 32767;
            txtPrincipioAtivo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtPrincipioAtivo.Name = "txtPrincipioAtivo";
            txtPrincipioAtivo.PasswordChar = '\0';
            txtPrincipioAtivo.PrefixSuffixText = null;
            txtPrincipioAtivo.ReadOnly = false;
            txtPrincipioAtivo.RightToLeft = RightToLeft.No;
            txtPrincipioAtivo.SelectedText = "";
            txtPrincipioAtivo.SelectionLength = 0;
            txtPrincipioAtivo.SelectionStart = 0;
            txtPrincipioAtivo.ShortcutsEnabled = true;
            txtPrincipioAtivo.Size = new Size(370, 60);
            txtPrincipioAtivo.TabIndex = 2;
            txtPrincipioAtivo.TabStop = false;
            txtPrincipioAtivo.TextAlign = HorizontalAlignment.Left;
            txtPrincipioAtivo.TrailingIcon = null;
            txtPrincipioAtivo.UseSystemPasswordChar = false;
            // 
            // txtTipoVenda
            // 
            txtTipoVenda.AnimateReadOnly = false;
            txtTipoVenda.AutoCompleteMode = AutoCompleteMode.None;
            txtTipoVenda.AutoCompleteSource = AutoCompleteSource.None;
            txtTipoVenda.BackgroundImageLayout = ImageLayout.None;
            txtTipoVenda.CharacterCasing = CharacterCasing.Normal;
            txtTipoVenda.Depth = 0;
            txtTipoVenda.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTipoVenda.HideSelection = true;
            txtTipoVenda.Hint = "Tipo de venda";
            txtTipoVenda.LeadingIcon = null;
            txtTipoVenda.Location = new Point(401, 145);
            txtTipoVenda.MaxLength = 32767;
            txtTipoVenda.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTipoVenda.Name = "txtTipoVenda";
            txtTipoVenda.PasswordChar = '\0';
            txtTipoVenda.PrefixSuffixText = null;
            txtTipoVenda.ReadOnly = false;
            txtTipoVenda.RightToLeft = RightToLeft.No;
            txtTipoVenda.SelectedText = "";
            txtTipoVenda.SelectionLength = 0;
            txtTipoVenda.SelectionStart = 0;
            txtTipoVenda.ShortcutsEnabled = true;
            txtTipoVenda.Size = new Size(370, 60);
            txtTipoVenda.TabIndex = 3;
            txtTipoVenda.TabStop = false;
            txtTipoVenda.TextAlign = HorizontalAlignment.Left;
            txtTipoVenda.TrailingIcon = null;
            txtTipoVenda.UseSystemPasswordChar = false;
            // 
            // cboCategoria
            // 
            cboCategoria.AutoResize = false;
            cboCategoria.BackColor = Color.FromArgb(255, 255, 255);
            cboCategoria.Depth = 0;
            cboCategoria.DrawMode = DrawMode.OwnerDrawVariable;
            cboCategoria.DropDownHeight = 218;
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.DropDownWidth = 370;
            cboCategoria.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboCategoria.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Hint = "Categoria";
            cboCategoria.IntegralHeight = false;
            cboCategoria.ItemHeight = 54;
            cboCategoria.Location = new Point(15, 218);
            cboCategoria.MaxDropDownItems = 4;
            cboCategoria.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(370, 60);
            cboCategoria.StartIndex = 0;
            cboCategoria.TabIndex = 4;
            // 
            // chkReceita
            // 
            chkReceita.AutoSize = true;
            chkReceita.Depth = 0;
            chkReceita.Location = new Point(401, 224);
            chkReceita.Margin = new Padding(0);
            chkReceita.MouseLocation = new Point(-1, -1);
            chkReceita.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            chkReceita.Name = "chkReceita";
            chkReceita.ReadOnly = false;
            chkReceita.Ripple = true;
            chkReceita.Size = new Size(217, 46);
            chkReceita.TabIndex = 5;
            chkReceita.Text = "Requer receita";
            chkReceita.UseAccentColor = false;
            chkReceita.UseVisualStyleBackColor = true;
            // 
            // cadastroMedicamento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Location = new Point(0, 0);
            Name = "cadastroMedicamento";
            Text = "Cadastro de Medicamentos";
            Controls.SetChildIndex(tabControlCadastro, 0);
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtPrincipioAtivo;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTipoVenda;
        private ReaLTaiizor.Controls.MaterialComboBox cboCategoria;
        private ReaLTaiizor.Controls.MaterialCheckBox chkReceita;
    }
}
