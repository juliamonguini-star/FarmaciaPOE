namespace FarmaciaApp.Cadastro
{
    partial class CadastroVenda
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
            dtpData = new DateTimePicker();
            txtDocumento = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtQuantidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboLote = new ReaLTaiizor.Controls.MaterialComboBox();
            btnAdicionarItem = new ReaLTaiizor.Controls.MaterialButton();
            cboPagamento = new ReaLTaiizor.Controls.MaterialComboBox();
            btnRemoverItem = new ReaLTaiizor.Controls.MaterialButton();
            dataGridView1 = new DataGridView();
            lblTotal = new ReaLTaiizor.Controls.MaterialLabel();
            tabControlCadastro.SuspendLayout();
            tabPageCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Size = new Size(794, 608);
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(lblTotal);
            tabPageCadastro.Controls.Add(dataGridView1);
            tabPageCadastro.Controls.Add(btnRemoverItem);
            tabPageCadastro.Controls.Add(cboPagamento);
            tabPageCadastro.Controls.Add(btnAdicionarItem);
            tabPageCadastro.Controls.Add(cboLote);
            tabPageCadastro.Controls.Add(txtQuantidade);
            tabPageCadastro.Controls.Add(txtDocumento);
            tabPageCadastro.Controls.Add(dtpData);
            tabPageCadastro.Size = new Size(786, 575);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpData, 0);
            tabPageCadastro.Controls.SetChildIndex(txtDocumento, 0);
            tabPageCadastro.Controls.SetChildIndex(txtQuantidade, 0);
            tabPageCadastro.Controls.SetChildIndex(cboLote, 0);
            tabPageCadastro.Controls.SetChildIndex(btnAdicionarItem, 0);
            tabPageCadastro.Controls.SetChildIndex(cboPagamento, 0);
            tabPageCadastro.Controls.SetChildIndex(btnRemoverItem, 0);
            tabPageCadastro.Controls.SetChildIndex(dataGridView1, 0);
            tabPageCadastro.Controls.SetChildIndex(lblTotal, 0);
            // 
            // dtpData
            // 
            dtpData.Format = DateTimePickerFormat.Short;
            dtpData.Location = new Point(15, 74);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(240, 27);
            dtpData.TabIndex = 1;
            // 
            // txtDocumento
            // 
            txtDocumento.AnimateReadOnly = false;
            txtDocumento.AutoCompleteMode = AutoCompleteMode.None;
            txtDocumento.AutoCompleteSource = AutoCompleteSource.None;
            txtDocumento.BackgroundImageLayout = ImageLayout.None;
            txtDocumento.CharacterCasing = CharacterCasing.Normal;
            txtDocumento.Depth = 0;
            txtDocumento.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDocumento.HideSelection = true;
            txtDocumento.Hint = "Documento";
            txtDocumento.LeadingIcon = null;
            txtDocumento.Location = new Point(271, 8);
            txtDocumento.MaxLength = 32767;
            txtDocumento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.PasswordChar = '\0';
            txtDocumento.PrefixSuffixText = null;
            txtDocumento.ReadOnly = false;
            txtDocumento.RightToLeft = RightToLeft.No;
            txtDocumento.SelectedText = "";
            txtDocumento.SelectionLength = 0;
            txtDocumento.SelectionStart = 0;
            txtDocumento.ShortcutsEnabled = true;
            txtDocumento.Size = new Size(250, 60);
            txtDocumento.TabIndex = 2;
            txtDocumento.TabStop = false;
            txtDocumento.TextAlign = HorizontalAlignment.Left;
            txtDocumento.TrailingIcon = null;
            txtDocumento.UseSystemPasswordChar = false;
            // 
            // txtQuantidade
            // 
            txtQuantidade.AnimateReadOnly = false;
            txtQuantidade.AutoCompleteMode = AutoCompleteMode.None;
            txtQuantidade.AutoCompleteSource = AutoCompleteSource.None;
            txtQuantidade.BackgroundImageLayout = ImageLayout.None;
            txtQuantidade.CharacterCasing = CharacterCasing.Normal;
            txtQuantidade.Depth = 0;
            txtQuantidade.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtQuantidade.HideSelection = true;
            txtQuantidade.Hint = "Quantidade";
            txtQuantidade.LeadingIcon = null;
            txtQuantidade.Location = new Point(537, 95);
            txtQuantidade.MaxLength = 32767;
            txtQuantidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.PasswordChar = '\0';
            txtQuantidade.PrefixSuffixText = null;
            txtQuantidade.ReadOnly = false;
            txtQuantidade.RightToLeft = RightToLeft.No;
            txtQuantidade.SelectedText = "";
            txtQuantidade.SelectionLength = 0;
            txtQuantidade.SelectionStart = 0;
            txtQuantidade.ShortcutsEnabled = true;
            txtQuantidade.Size = new Size(234, 60);
            txtQuantidade.TabIndex = 5;
            txtQuantidade.TabStop = false;
            txtQuantidade.TextAlign = HorizontalAlignment.Left;
            txtQuantidade.TrailingIcon = null;
            txtQuantidade.UseSystemPasswordChar = false;
            // 
            // cboLote
            // 
            cboLote.AutoResize = false;
            cboLote.BackColor = Color.FromArgb(255, 255, 255);
            cboLote.Depth = 0;
            cboLote.DrawMode = DrawMode.OwnerDrawVariable;
            cboLote.DropDownHeight = 218;
            cboLote.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLote.DropDownWidth = 506;
            cboLote.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboLote.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboLote.FormattingEnabled = true;
            cboLote.Hint = "Lote";
            cboLote.IntegralHeight = false;
            cboLote.ItemHeight = 54;
            cboLote.Location = new Point(15, 109);
            cboLote.MaxDropDownItems = 4;
            cboLote.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboLote.Name = "cboLote";
            cboLote.Size = new Size(506, 60);
            cboLote.StartIndex = 0;
            cboLote.TabIndex = 4;
            // 
            // btnAdicionarItem
            // 
            btnAdicionarItem.AutoSize = false;
            btnAdicionarItem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionarItem.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionarItem.Depth = 0;
            btnAdicionarItem.HighEmphasis = true;
            btnAdicionarItem.Icon = null;
            btnAdicionarItem.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionarItem.Location = new Point(14, 178);
            btnAdicionarItem.Margin = new Padding(4, 6, 4, 6);
            btnAdicionarItem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionarItem.Name = "btnAdicionarItem";
            btnAdicionarItem.NoAccentTextColor = Color.Empty;
            btnAdicionarItem.Size = new Size(170, 45);
            btnAdicionarItem.TabIndex = 6;
            btnAdicionarItem.Text = "Adicionar Item";
            btnAdicionarItem.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionarItem.UseAccentColor = false;
            btnAdicionarItem.UseVisualStyleBackColor = true;
            // 
            // cboPagamento
            // 
            cboPagamento.AutoResize = false;
            cboPagamento.BackColor = Color.FromArgb(255, 255, 255);
            cboPagamento.Depth = 0;
            cboPagamento.DrawMode = DrawMode.OwnerDrawVariable;
            cboPagamento.DropDownHeight = 218;
            cboPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPagamento.DropDownWidth = 234;
            cboPagamento.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboPagamento.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboPagamento.FormattingEnabled = true;
            cboPagamento.Hint = "Forma de Pagamento";
            cboPagamento.IntegralHeight = false;
            cboPagamento.ItemHeight = 54;
            cboPagamento.Location = new Point(537, 20);
            cboPagamento.MaxDropDownItems = 4;
            cboPagamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboPagamento.Name = "cboPagamento";
            cboPagamento.Size = new Size(234, 60);
            cboPagamento.StartIndex = 0;
            cboPagamento.TabIndex = 3;
            // 
            // btnRemoverItem
            // 
            btnRemoverItem.AutoSize = false;
            btnRemoverItem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemoverItem.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemoverItem.Depth = 0;
            btnRemoverItem.HighEmphasis = true;
            btnRemoverItem.Icon = null;
            btnRemoverItem.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemoverItem.Location = new Point(200, 178);
            btnRemoverItem.Margin = new Padding(4, 6, 4, 6);
            btnRemoverItem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemoverItem.Name = "btnRemoverItem";
            btnRemoverItem.NoAccentTextColor = Color.Empty;
            btnRemoverItem.Size = new Size(170, 45);
            btnRemoverItem.TabIndex = 7;
            btnRemoverItem.Text = "Remover Item";
            btnRemoverItem.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemoverItem.UseAccentColor = false;
            btnRemoverItem.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(15, 280);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(756, 170);
            dataGridView1.TabIndex = 8;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Depth = 0;
            lblTotal.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTotal.Location = new Point(15, 462);
            lblTotal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(122, 24);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "Total: R$ 0,00";
            // 
            // CadastroVenda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 689);
            Location = new Point(0, 0);
            Name = "CadastroVenda";
            Text = "Registro de Vendas";
            tabControlCadastro.ResumeLayout(false);
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboLote;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtQuantidade;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDocumento;
        private DateTimePicker dtpData;
        private ReaLTaiizor.Controls.MaterialLabel lblTotal;
        private DataGridView dataGridView1;
        private ReaLTaiizor.Controls.MaterialButton btnRemoverItem;
        private ReaLTaiizor.Controls.MaterialComboBox cboPagamento;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionarItem;
    }
}