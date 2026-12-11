using Contatos.Application.Interfaces;
using Contatos.Domain.Entities;
using Contatos.Infrastructure.Services;

namespace Contatos.UI;

public partial class frmContatos : Form
{
    private readonly IContatoService _service;
    private int? _idSelecionado; // null = nenhum contato selecionado

    public frmContatos(IContatoService service)
    {
        InitializeComponent();
        _service = service;
    }

    // ---------- LISTAR (GET /api/contatos) ----------
    private async void frmContatos_Load(object sender, EventArgs e)
    {
        await CarregarListaAsync();
    }

    private async Task CarregarListaAsync()
    {
        try
        {
            dgvContatos.DataSource = await _service.ObterTodosAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
    }

    private async void btnRecarregar_Click(object sender, EventArgs e)
    {
        await CarregarListaAsync();
    }

    // ---------- SELECIONAR (GET /api/contatos/{id}) ----------
    private async void dgvContatos_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return; // clicou no cabeçalho
        var linha = dgvContatos.Rows[e.RowIndex];
        int id = Convert.ToInt32(linha.Cells["Id"].Value);
        try
        {
            var contato = await _service.ObterPorIdAsync(id);
            if (contato == null)
            {
                MostrarErro("Contato não encontrado.");
                return;
            }
            _idSelecionado = contato.Id;
            lblId.Text = $"ID: {contato.Id}";
            txtNome.Text = contato.Nome;
            txtTelefone.Text = contato.Telefone;
            txtEmail.Text = contato.Email ?? "";
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
    }

    // ---------- CADASTRAR (POST /api/contatos) ----------
    private async void btnCadastrar_Click(object sender, EventArgs e)
    {
        try
        {
            await _service.CriarAsync(LerCampos());
            MessageBox.Show("Contato cadastrado!", "Sucesso");
            Limpar();
            await CarregarListaAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
    }

    // ---------- ATUALIZAR (PUT /api/contatos/{id}) ----------
    private async void btnAtualizar_Click(object sender, EventArgs e)
    {
        if (_idSelecionado == null)
        {
            MostrarErro("Selecione um contato na lista.");
            return;
        }

        try
        {
            await _service.AtualizarAsync(LerCampos());
            MessageBox.Show("Contato atualizado!", "Sucesso");
            await CarregarListaAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
    }

    // ---------- EXCLUIR (DELETE /api/contatos/{id}) ----------
    private async void btnExcluir_Click(object sender, EventArgs e)
    {
        if (_idSelecionado == null)
        {
            MostrarErro("Selecione um contato na lista.");
            return;
        }
        var resposta = MessageBox.Show($"Deseja excluir {txtNome.Text}?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (resposta != DialogResult.Yes) return;
        try
        {
            await _service.DeletarAsync(_idSelecionado.Value);
            Limpar();
            await CarregarListaAsync();
        }
        catch (ApiException ex)
        {
            MostrarErro(ex.Message);
        }
    }

    // ---------- AUXILIARES ----------
    private void btnNovo_Click(object sender, EventArgs e)
    {
        Limpar();
    }

    private Contato LerCampos()
    {
        return new Contato
        {
            Id = _idSelecionado ?? 0,
            Nome = txtNome.Text.Trim(),
            Telefone = txtTelefone.Text.Trim(),
            Email = string.IsNullOrWhiteSpace(txtEmail.Text)
                ? null
                : txtEmail.Text.Trim()
        };
    }

    private void Limpar()
    {
        _idSelecionado = null;
        lblId.Text = "ID: -";
        txtNome.Clear();
        txtTelefone.Clear();
        txtEmail.Clear();
        txtNome.Focus();
    }

    private static void MostrarErro(string mensagem)
    {
        MessageBox.Show(mensagem, "Erro",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
