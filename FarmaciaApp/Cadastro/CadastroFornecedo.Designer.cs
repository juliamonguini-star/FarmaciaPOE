namespace FarmaciaApp.Cadastro
{
    partial class CadastroFornecedo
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
            txtRazaoSocial = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtCnpj = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtTelefone = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            SuspendLayout();
            tabControlCadastro.Size = new Size(794, 369);
            tabPageCadastro.Controls.Add(txtRazaoSocial);
            tabPageCadastro.Controls.Add(txtCnpj);
            tabPageCadastro.Controls.Add(txtTelefone);
            tabPageCadastro.Size = new Size(786, 336);
            // txtRazaoSocial
            txtRazaoSocial.AnimateReadOnly = false;
            txtRazaoSocial.Depth = 0;
            txtRazaoSocial.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRazaoSocial.Hint = "Razão Social";
            txtRazaoSocial.LeadingIcon = null;
            txtRazaoSocial.Location = new Point(15, 75);
            txtRazaoSocial.MaxLength = 32767;
            txtRazaoSocial.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtRazaoSocial.Name = "txtRazaoSocial";
            txtRazaoSocial.Size = new Size(756, 60);
            txtRazaoSocial.TabIndex = 1;
            txtRazaoSocial.TrailingIcon = null;
            // txtCnpj
            txtCnpj.AnimateReadOnly = false;
            txtCnpj.Depth = 0;
            txtCnpj.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCnpj.Hint = "CNPJ";
            txtCnpj.LeadingIcon = null;
            txtCnpj.Location = new Point(15, 145);
            txtCnpj.MaxLength = 32767;
            txtCnpj.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCnpj.Name = "txtCnpj";
            txtCnpj.Size = new Size(370, 60);
            txtCnpj.TabIndex = 2;
            txtCnpj.TrailingIcon = null;
            // txtTelefone
            txtTelefone.AnimateReadOnly = false;
            txtTelefone.Depth = 0;
            txtTelefone.Font = new Font("Roboto", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTelefone.Hint = "Telefone";
            txtTelefone.LeadingIcon = null;
            txtTelefone.Location = new Point(401, 145);
            txtTelefone.MaxLength = 32767;
            txtTelefone.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(370, 60);
            txtTelefone.TabIndex = 3;
            txtTelefone.TrailingIcon = null;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "CadastroFornecedo";
            Text = "Cadastro de Fornecedores";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtRazaoSocial;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCnpj;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtTelefone;
    }
}
