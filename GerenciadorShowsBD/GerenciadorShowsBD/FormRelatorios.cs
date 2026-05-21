using GerenciadorShowsBD.Data;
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
    public partial class FormRelatorios : Form
    {
        public FormRelatorios()
        {
            InitializeComponent();
            CarregarRelatorio();
        }

        private void CarregarRelatorio()
        {
            try
            {
                using (var conexao = ConnectionFactory.GetConnection())
                {
                    conexao.Open();

                    string sql = @"
            SELECT 
                Ingresso.id,
                ShowEvento.nome_evento,
                Ingresso.tipo_ingresso,
                Ingresso.nome_comprador

            FROM Ingresso

            INNER JOIN ShowEvento
            ON Ingresso.id_show = ShowEvento.id";

                    var relatorio = conexao.Query(sql);

                    lstRelatorio.Items.Clear();

                    foreach (var item in relatorio)
                    {
                        lstRelatorio.Items.Add(
                            $"ID:{item.id} | " +
                            $"Show: {item.nome_evento} | " +
                            $"Ingresso: {item.tipo_ingresso} | " +
                            $"Comprador: {item.nome_comprador}"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
            "Tem certeza que deseja fechar o sistema?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Exclamation
   );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstRelatorio.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Selecione um ingresso!",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    "Tem certeza que deseja excluir este ingresso?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    string itemSelecionado =
                        lstRelatorio.SelectedItem.ToString();

                    int inicio = itemSelecionado.IndexOf("ID:") + 3;

                    int fim = itemSelecionado.IndexOf("|");

                    string idTexto =
                        itemSelecionado.Substring(inicio, fim - inicio);

                    int id = int.Parse(idTexto);

                    using (var conexao = ConnectionFactory.GetConnection())
                    {
                        conexao.Open();

                        string sql =
                            "DELETE FROM Ingresso WHERE id = @id";

                        conexao.Execute(sql, new { id });
                    }

                    MessageBox.Show(
                        "Ingresso excluído com sucesso!"
                    );

                    CarregarRelatorio();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
