using Dapper;
using GerenciadorShowsBD.Data;
using GerenciadorShowsBD.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GerenciadorShowsBD
{
    public partial class FormShows : Form
    {
        public FormShows()
        {
            InitializeComponent();
        }

        FormIngressos novoForm;

        private void lblLocal_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
               "Tem certeza que deseja ir para a próxima página?",
               "!!ATENÇÃO!!",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );
            if (resultado == DialogResult.Yes)
            {
                FormIngressos novoForm = new FormIngressos();
                novoForm.ShowDialog();
            }
        }

        private void btnSalvar2_Click(object sender, EventArgs e)
        {
            if (cmbArtistas.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecione um artista!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNomeEvento.Text) || string.IsNullOrWhiteSpace(txtLocal.Text))
            {
                MessageBox.Show("Todos os campos de texto devem ser preenchidos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCapacidade.Text, out int capacidade) || capacidade <= 0)
            {
                MessageBox.Show("A capacidade deve ser um número inteiro válido maior que zero!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ShowEvento novoShow = new ShowEvento
                {
                    IdArtista = (int)cmbArtistas.SelectedValue,
                    NomeEvento = txtNomeEvento.Text.Trim(),
                    DataShow = dtpDataShow.Value,
                    LocalShow = txtLocal.Text.Trim(),
                    CapacidadeMaxima = capacidade
                };

                ShowRepository repo = new ShowRepository();
                repo.Inserir(novoShow);

                MessageBox.Show("Show cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNomeEvento.Clear();
                txtLocal.Clear();
                txtCapacidade.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar no banco de dados: {ex.Message}", "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FormShows_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = ConnectionFactory.GetConnection())
                {
                    string sql = "SELECT id AS Id, nome AS Nome FROM Pessoa WHERE tipo_pessoa = 'Artista'";
                    var artistas = db.Query<Pessoa>(sql).ToList();

                    
                    cmbArtistas.DataSource = artistas;
                    cmbArtistas.DisplayMember = "Nome"; 
                    cmbArtistas.ValueMember = "Id";     

                    cmbArtistas.SelectedIndex = -1; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar lista de artistas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
