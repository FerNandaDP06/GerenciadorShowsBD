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
using Dapper;

namespace GerenciadorShowsBD
{
    public partial class FormIngressos : Form
    {
        public FormIngressos()
        {
            InitializeComponent();
            cmbTipoIngresso.Items.Add("Pista");
            cmbTipoIngresso.Items.Add("Camarote");
            cmbTipoIngresso.Items.Add("VIP Frontstage");
            CarregarShows();
        }

        private void CarregarShows()
        {
            using (var conexao = ConnectionFactory.GetConnection())
            {
                string sql = "SELECT id, nome_evento FROM ShowEvento";

                var shows = conexao.Query<dynamic>(sql).ToList();

                cmbShows.DataSource = shows;

                cmbShows.DisplayMember = "nome_evento";

                cmbShows.ValueMember = "id";
            }
        }

        FormRelatorios novoForm;

        private void cmbTipoIngresso_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblVendaIngressos_Click(object sender, EventArgs e)
        {

        }

        private void btnContinuar2_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
               "Tem certeza que deseja ir para a próxima página?",
               "!!ATENÇÃO!!",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );
            if (resultado == DialogResult.Yes)
            {
                FormRelatorios novoForm = new FormRelatorios();
                novoForm.ShowDialog();
            }
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbShows.SelectedItem == null ||
                    cmbTipoIngresso.SelectedItem == null ||
                    string.IsNullOrWhiteSpace(txtComprador.Text) ||
                    string.IsNullOrWhiteSpace(txtPreco.Text))
                {
                    MessageBox.Show("Preencha todos os campos!");

                    return;
                }

                Ingresso ingresso = new Ingresso();

                ingresso.IdShow = (int)cmbShows.SelectedValue;

                ingresso.TipoIngresso =
                    cmbTipoIngresso.SelectedItem.ToString();

                ingresso.Preco =
                    decimal.Parse(txtPreco.Text);

                ingresso.NomeComprador =
                    txtComprador.Text;

                IngressoRepository repo =
                    new IngressoRepository();

                repo.Inserir(ingresso);

                MessageBox.Show("Ingresso vendido!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
