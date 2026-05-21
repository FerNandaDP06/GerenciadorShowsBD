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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        FormArtistas novoForm;
        private void btnIniciar_Click(object sender, EventArgs e)
        {

            DialogResult resultado = MessageBox.Show(
                "Tem certeza que deseja iniciar o processo?",
                "Confirmação:",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
);
            if (resultado == DialogResult.Yes)
            {
                FormArtistas novoForm = new FormArtistas();
                novoForm.ShowDialog();
            }

            //novoForm = new FormArtistas();
            //novoForm.ShowDialog();
            //MessageBox.Show("Tem certeza que deseja Iniciar o processo?",
            //"!!ATENÇÃO!!", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

        }
    }
}
