namespace GerenciadorShowsBD
{
    partial class FormShows
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCadastro = new System.Windows.Forms.Label();
            this.lblArtista = new System.Windows.Forms.Label();
            this.cmbArtistas = new System.Windows.Forms.ComboBox();
            this.lblDia = new System.Windows.Forms.Label();
            this.dtpDataShow = new System.Windows.Forms.DateTimePicker();
            this.lblNomeEvento = new System.Windows.Forms.Label();
            this.pnlLinha = new System.Windows.Forms.Panel();
            this.txtNomeEvento = new System.Windows.Forms.TextBox();
            this.lblLocal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLocal = new System.Windows.Forms.TextBox();
            this.txtCapacidade = new System.Windows.Forms.TextBox();
            this.btnSalvar2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCadastro
            // 
            this.lblCadastro.AutoSize = true;
            this.lblCadastro.Font = new System.Drawing.Font("Britannic Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCadastro.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblCadastro.Location = new System.Drawing.Point(43, 9);
            this.lblCadastro.Name = "lblCadastro";
            this.lblCadastro.Size = new System.Drawing.Size(270, 33);
            this.lblCadastro.TabIndex = 0;
            this.lblCadastro.Text = "Cadastro De Shows";
            // 
            // lblArtista
            // 
            this.lblArtista.AutoSize = true;
            this.lblArtista.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArtista.ForeColor = System.Drawing.Color.White;
            this.lblArtista.Location = new System.Drawing.Point(12, 74);
            this.lblArtista.Name = "lblArtista";
            this.lblArtista.Size = new System.Drawing.Size(75, 22);
            this.lblArtista.TabIndex = 1;
            this.lblArtista.Text = "Artista:";
            // 
            // cmbArtistas
            // 
            this.cmbArtistas.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbArtistas.FormattingEnabled = true;
            this.cmbArtistas.Location = new System.Drawing.Point(93, 71);
            this.cmbArtistas.Name = "cmbArtistas";
            this.cmbArtistas.Size = new System.Drawing.Size(255, 30);
            this.cmbArtistas.TabIndex = 2;
            // 
            // lblDia
            // 
            this.lblDia.AutoSize = true;
            this.lblDia.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDia.ForeColor = System.Drawing.Color.White;
            this.lblDia.Location = new System.Drawing.Point(12, 122);
            this.lblDia.Name = "lblDia";
            this.lblDia.Size = new System.Drawing.Size(128, 22);
            this.lblDia.TabIndex = 3;
            this.lblDia.Text = "Dia Do Show:";
            // 
            // dtpDataShow
            // 
            this.dtpDataShow.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDataShow.Location = new System.Drawing.Point(148, 122);
            this.dtpDataShow.Name = "dtpDataShow";
            this.dtpDataShow.Size = new System.Drawing.Size(413, 26);
            this.dtpDataShow.TabIndex = 4;
            // 
            // lblNomeEvento
            // 
            this.lblNomeEvento.AutoSize = true;
            this.lblNomeEvento.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeEvento.ForeColor = System.Drawing.Color.White;
            this.lblNomeEvento.Location = new System.Drawing.Point(12, 203);
            this.lblNomeEvento.Name = "lblNomeEvento";
            this.lblNomeEvento.Size = new System.Drawing.Size(225, 22);
            this.lblNomeEvento.TabIndex = 5;
            this.lblNomeEvento.Text = "Nome Do Evento (Show):";
            // 
            // pnlLinha
            // 
            this.pnlLinha.BackColor = System.Drawing.Color.White;
            this.pnlLinha.Location = new System.Drawing.Point(-3, 170);
            this.pnlLinha.Name = "pnlLinha";
            this.pnlLinha.Size = new System.Drawing.Size(893, 10);
            this.pnlLinha.TabIndex = 6;
            // 
            // txtNomeEvento
            // 
            this.txtNomeEvento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNomeEvento.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomeEvento.Location = new System.Drawing.Point(324, 195);
            this.txtNomeEvento.Name = "txtNomeEvento";
            this.txtNomeEvento.Size = new System.Drawing.Size(350, 30);
            this.txtNomeEvento.TabIndex = 7;
            // 
            // lblLocal
            // 
            this.lblLocal.AutoSize = true;
            this.lblLocal.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocal.ForeColor = System.Drawing.Color.White;
            this.lblLocal.Location = new System.Drawing.Point(12, 250);
            this.lblLocal.Name = "lblLocal";
            this.lblLocal.Size = new System.Drawing.Size(223, 22);
            this.lblLocal.TabIndex = 8;
            this.lblLocal.Text = "Local Do Evento (Show):";
            this.lblLocal.Click += new System.EventHandler(this.lblLocal_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 298);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(280, 22);
            this.label1.TabIndex = 9;
            this.label1.Text = "Capacidade Do Evento (Show):";
            // 
            // txtLocal
            // 
            this.txtLocal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLocal.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLocal.ForeColor = System.Drawing.Color.Black;
            this.txtLocal.Location = new System.Drawing.Point(324, 242);
            this.txtLocal.Name = "txtLocal";
            this.txtLocal.Size = new System.Drawing.Size(350, 30);
            this.txtLocal.TabIndex = 10;
            // 
            // txtCapacidade
            // 
            this.txtCapacidade.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCapacidade.Location = new System.Drawing.Point(324, 290);
            this.txtCapacidade.Name = "txtCapacidade";
            this.txtCapacidade.Size = new System.Drawing.Size(350, 30);
            this.txtCapacidade.TabIndex = 11;
            // 
            // btnSalvar2
            // 
            this.btnSalvar2.BackColor = System.Drawing.Color.LavenderBlush;
            this.btnSalvar2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar2.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.btnSalvar2.Location = new System.Drawing.Point(591, 336);
            this.btnSalvar2.Name = "btnSalvar2";
            this.btnSalvar2.Size = new System.Drawing.Size(83, 31);
            this.btnSalvar2.TabIndex = 12;
            this.btnSalvar2.Text = "Salvar";
            this.btnSalvar2.UseVisualStyleBackColor = false;
            this.btnSalvar2.Click += new System.EventHandler(this.btnSalvar2_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.button1.Location = new System.Drawing.Point(729, 410);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 31);
            this.button1.TabIndex = 13;
            this.button1.Text = "Continuar ➤";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormShows
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.ClientSize = new System.Drawing.Size(882, 453);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnSalvar2);
            this.Controls.Add(this.txtCapacidade);
            this.Controls.Add(this.txtLocal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLocal);
            this.Controls.Add(this.txtNomeEvento);
            this.Controls.Add(this.pnlLinha);
            this.Controls.Add(this.lblNomeEvento);
            this.Controls.Add(this.dtpDataShow);
            this.Controls.Add(this.lblDia);
            this.Controls.Add(this.cmbArtistas);
            this.Controls.Add(this.lblArtista);
            this.Controls.Add(this.lblCadastro);
            this.Name = "FormShows";
            this.Text = "FormShows";
            this.Load += new System.EventHandler(this.FormShows_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCadastro;
        private System.Windows.Forms.Label lblArtista;
        private System.Windows.Forms.ComboBox cmbArtistas;
        private System.Windows.Forms.Label lblDia;
        private System.Windows.Forms.DateTimePicker dtpDataShow;
        private System.Windows.Forms.Label lblNomeEvento;
        private System.Windows.Forms.Panel pnlLinha;
        private System.Windows.Forms.TextBox txtNomeEvento;
        private System.Windows.Forms.Label lblLocal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLocal;
        private System.Windows.Forms.TextBox txtCapacidade;
        private System.Windows.Forms.Button btnSalvar2;
        private System.Windows.Forms.Button button1;
    }
}