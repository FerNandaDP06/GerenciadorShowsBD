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
    public partial class FormArtistas : Form
    {
        public FormArtistas()
        {
            InitializeComponent();
            CarregarArtistas();
        }

        FormShows novoForm;

        private void CarregarArtistas()
        {
            try
            {
                using (var conexao = ConnectionFactory.GetConnection())
                {
                    conexao.Open();

                    string sql = "SELECT nome FROM Pessoa WHERE tipo_pessoa = 'Artista'";

                    var artistas = conexao.Query<string>(sql);

                    lstArtistas.Items.Clear();

                    foreach (var artista in artistas)
                    {
                        lstArtistas.Items.Add(artista);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FormArtistas_Load(object sender, EventArgs e)
        {

        }

        private void lblArtistas_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
            //label -> lblDocumento;
        {

        }

        private void btnContinuar1_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "Tem certeza que deseja ir para a próxima página?",
                "!!ATENÇÃO!!",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (resultado == DialogResult.Yes)
            {
                FormShows novoForm = new FormShows();
                novoForm.ShowDialog();
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                // VALIDAÇÃO DOS CAMPOS
                if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                    string.IsNullOrWhiteSpace(txtDocumento.Text))
                {
                    MessageBox.Show(
                        "Preencha todos os campos!",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                using (var conexao = ConnectionFactory.GetConnection())
                {
                    conexao.Open();

                    string sql = @"
                    INSERT INTO Pessoa(nome, documento, tipo_pessoa)
                    VALUES(@nome, @documento, 'Artista')";

                    conexao.Execute(sql, new
                    {
                        nome = txtNome.Text,
                        documento = txtDocumento.Text
                    });

                    MessageBox.Show("Artista salvo com sucesso!");

                    CarregarArtistas();

                    // LIMPAR CAMPOS
                    txtNome.Clear();
                    txtDocumento.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
