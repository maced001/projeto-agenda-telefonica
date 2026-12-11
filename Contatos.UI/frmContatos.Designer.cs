namespace Contatos.UI
{
    partial class frmContatos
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
            lblId = new Label();
            lblNome = new Label();
            lblTelefone = new Label();
            lblEmail = new Label();
            lblGrade = new Label();
            txtNome = new TextBox();
            txtTelefone = new TextBox();
            txtEmail = new TextBox();
            btnNovo = new Button();
            btnCadastrar = new Button();
            btnAtualizar = new Button();
            btnExcluir = new Button();
            btnRecarregar = new Button();
            dgvContatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvContatos).BeginInit();
            SuspendLayout();
            //
            // lblId
            //
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblId.ForeColor = Color.FromArgb(0, 70, 130);
            lblId.Location = new Point(20, 15);
            lblId.Name = "lblId";
            lblId.Size = new Size(34, 15);
            lblId.TabIndex = 0;
            lblId.Text = "ID: -";
            //
            // lblNome
            //
            lblNome.AutoSize = true;
            lblNome.Location = new Point(20, 42);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome";
            //
            // txtNome
            //
            txtNome.Location = new Point(20, 62);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(330, 23);
            txtNome.TabIndex = 2;
            //
            // lblTelefone
            //
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new Point(370, 42);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(51, 15);
            lblTelefone.TabIndex = 3;
            lblTelefone.Text = "Telefone";
            //
            // txtTelefone
            //
            txtTelefone.Location = new Point(370, 62);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(290, 23);
            txtTelefone.TabIndex = 4;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 98);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 15);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "E-mail";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(20, 118);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(640, 23);
            txtEmail.TabIndex = 6;
            //
            // btnNovo
            //
            btnNovo.Location = new Point(20, 158);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(110, 32);
            btnNovo.TabIndex = 7;
            btnNovo.Text = "Novo / Limpar";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            //
            // btnCadastrar
            //
            btnCadastrar.BackColor = Color.FromArgb(46, 125, 80);
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(140, 158);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(90, 32);
            btnCadastrar.TabIndex = 8;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            //
            // btnAtualizar
            //
            btnAtualizar.BackColor = Color.FromArgb(0, 70, 130);
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.FlatAppearance.BorderSize = 0;
            btnAtualizar.ForeColor = Color.White;
            btnAtualizar.Location = new Point(240, 158);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(90, 32);
            btnAtualizar.TabIndex = 9;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            //
            // btnExcluir
            //
            btnExcluir.BackColor = Color.FromArgb(192, 57, 43);
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.FlatAppearance.BorderSize = 0;
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(340, 158);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(90, 32);
            btnExcluir.TabIndex = 10;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            //
            // btnRecarregar
            //
            btnRecarregar.Location = new Point(440, 158);
            btnRecarregar.Name = "btnRecarregar";
            btnRecarregar.Size = new Size(100, 32);
            btnRecarregar.TabIndex = 11;
            btnRecarregar.Text = "Recarregar";
            btnRecarregar.UseVisualStyleBackColor = true;
            btnRecarregar.Click += btnRecarregar_Click;
            //
            // lblGrade
            //
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(20, 205);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(35, 15);
            lblGrade.TabIndex = 12;
            lblGrade.Text = "Grade";
            //
            // dgvContatos
            //
            dgvContatos.AllowUserToAddRows = false;
            dgvContatos.AllowUserToDeleteRows = false;
            dgvContatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvContatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContatos.BackgroundColor = SystemColors.Window;
            dgvContatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContatos.Location = new Point(20, 225);
            dgvContatos.MultiSelect = false;
            dgvContatos.Name = "dgvContatos";
            dgvContatos.ReadOnly = true;
            dgvContatos.RowHeadersVisible = false;
            dgvContatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContatos.Size = new Size(640, 245);
            dgvContatos.TabIndex = 13;
            dgvContatos.CellClick += dgvContatos_CellClick;
            //
            // frmContatos
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 491);
            Controls.Add(dgvContatos);
            Controls.Add(lblGrade);
            Controls.Add(btnRecarregar);
            Controls.Add(btnExcluir);
            Controls.Add(btnAtualizar);
            Controls.Add(btnCadastrar);
            Controls.Add(btnNovo);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelefone);
            Controls.Add(lblTelefone);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(lblId);
            MinimumSize = new Size(700, 530);
            Name = "frmContatos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "📒 Agenda Telefônica";
            Load += frmContatos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblId;
        private Label lblNome;
        private Label lblTelefone;
        private Label lblEmail;
        private Label lblGrade;
        private TextBox txtNome;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private Button btnNovo;
        private Button btnCadastrar;
        private Button btnAtualizar;
        private Button btnExcluir;
        private Button btnRecarregar;
        private DataGridView dgvContatos;
    }
}
