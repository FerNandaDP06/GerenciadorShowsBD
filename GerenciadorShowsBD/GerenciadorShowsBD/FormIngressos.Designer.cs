namespace GerenciadorShowsBD
{
    partial class FormIngressos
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
            this.cmbShows = new System.Windows.Forms.ComboBox();
            this.cmbTipoIngresso = new System.Windows.Forms.ComboBox();
            this.lblVendaIngressos = new System.Windows.Forms.Label();
            this.lblSelecionarShow = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblComprador = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtComprador = new System.Windows.Forms.TextBox();
            this.txtPreco = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblPreço = new System.Windows.Forms.Label();
            this.btnVender = new System.Windows.Forms.Button();
            this.btnContinuar2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmbShows
            // 
            this.cmbShows.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbShows.FormattingEnabled = true;
            this.cmbShows.Location = new System.Drawing.Point(138, 100);
            this.cmbShows.Name = "cmbShows";
            this.cmbShows.Size = new System.Drawing.Size(282, 30);
            this.cmbShows.TabIndex = 0;
            // 
            // cmbTipoIngresso
            // 
            this.cmbTipoIngresso.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoIngresso.FormattingEnabled = true;
            this.cmbTipoIngresso.Location = new System.Drawing.Point(457, 100);
            this.cmbTipoIngresso.Name = "cmbTipoIngresso";
            this.cmbTipoIngresso.Size = new System.Drawing.Size(282, 30);
            this.cmbTipoIngresso.TabIndex = 1;
            this.cmbTipoIngresso.SelectedIndexChanged += new System.EventHandler(this.cmbTipoIngresso_SelectedIndexChanged);
            // 
            // lblVendaIngressos
            // 
            this.lblVendaIngressos.AutoSize = true;
            this.lblVendaIngressos.Font = new System.Drawing.Font("Britannic Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVendaIngressos.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblVendaIngressos.Location = new System.Drawing.Point(310, 9);
            this.lblVendaIngressos.Name = "lblVendaIngressos";
            this.lblVendaIngressos.Size = new System.Drawing.Size(276, 33);
            this.lblVendaIngressos.TabIndex = 2;
            this.lblVendaIngressos.Text = "Venda De Ingressos";
            this.lblVendaIngressos.Click += new System.EventHandler(this.lblVendaIngressos_Click);
            // 
            // lblSelecionarShow
            // 
            this.lblSelecionarShow.AutoSize = true;
            this.lblSelecionarShow.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelecionarShow.ForeColor = System.Drawing.Color.White;
            this.lblSelecionarShow.Location = new System.Drawing.Point(204, 75);
            this.lblSelecionarShow.Name = "lblSelecionarShow";
            this.lblSelecionarShow.Size = new System.Drawing.Size(162, 22);
            this.lblSelecionarShow.TabIndex = 3;
            this.lblSelecionarShow.Text = "Selecionar Show:";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.ForeColor = System.Drawing.Color.White;
            this.lblTipo.Location = new System.Drawing.Point(529, 75);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(165, 22);
            this.lblTipo.TabIndex = 4;
            this.lblTipo.Text = "Tipo de Ingresso:";
            // 
            // lblComprador
            // 
            this.lblComprador.AutoSize = true;
            this.lblComprador.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComprador.ForeColor = System.Drawing.Color.White;
            this.lblComprador.Location = new System.Drawing.Point(12, 232);
            this.lblComprador.Name = "lblComprador";
            this.lblComprador.Size = new System.Drawing.Size(208, 22);
            this.lblComprador.TabIndex = 5;
            this.lblComprador.Text = "Nome Do Comprador: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Britannic Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.LavenderBlush;
            this.label2.Location = new System.Drawing.Point(11, 192);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 26);
            this.label2.TabIndex = 6;
            this.label2.Text = "Informações:";
            // 
            // txtComprador
            // 
            this.txtComprador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComprador.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComprador.Location = new System.Drawing.Point(226, 224);
            this.txtComprador.Name = "txtComprador";
            this.txtComprador.Size = new System.Drawing.Size(407, 30);
            this.txtComprador.TabIndex = 7;
            // 
            // txtPreco
            // 
            this.txtPreco.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPreco.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPreco.Location = new System.Drawing.Point(86, 268);
            this.txtPreco.Name = "txtPreco";
            this.txtPreco.Size = new System.Drawing.Size(252, 30);
            this.txtPreco.TabIndex = 8;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(-1, 161);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(888, 10);
            this.panel1.TabIndex = 9;
            // 
            // lblPreço
            // 
            this.lblPreço.AutoSize = true;
            this.lblPreço.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreço.ForeColor = System.Drawing.Color.White;
            this.lblPreço.Location = new System.Drawing.Point(12, 276);
            this.lblPreço.Name = "lblPreço";
            this.lblPreço.Size = new System.Drawing.Size(68, 22);
            this.lblPreço.TabIndex = 10;
            this.lblPreço.Text = "Preço:";
            // 
            // btnVender
            // 
            this.btnVender.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.btnVender.Location = new System.Drawing.Point(505, 314);
            this.btnVender.Name = "btnVender";
            this.btnVender.Size = new System.Drawing.Size(128, 29);
            this.btnVender.TabIndex = 11;
            this.btnVender.Text = "Confirmar";
            this.btnVender.UseVisualStyleBackColor = true;
            this.btnVender.Click += new System.EventHandler(this.btnVender_Click);
            // 
            // btnContinuar2
            // 
            this.btnContinuar2.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContinuar2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.btnContinuar2.Location = new System.Drawing.Point(729, 410);
            this.btnContinuar2.Name = "btnContinuar2";
            this.btnContinuar2.Size = new System.Drawing.Size(141, 31);
            this.btnContinuar2.TabIndex = 12;
            this.btnContinuar2.Text = "Continuar ➤";
            this.btnContinuar2.UseVisualStyleBackColor = true;
            this.btnContinuar2.Click += new System.EventHandler(this.btnContinuar2_Click);
            // 
            // FormIngressos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.ClientSize = new System.Drawing.Size(882, 453);
            this.Controls.Add(this.btnContinuar2);
            this.Controls.Add(this.btnVender);
            this.Controls.Add(this.lblPreço);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtPreco);
            this.Controls.Add(this.txtComprador);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblComprador);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.lblSelecionarShow);
            this.Controls.Add(this.lblVendaIngressos);
            this.Controls.Add(this.cmbTipoIngresso);
            this.Controls.Add(this.cmbShows);
            this.Name = "FormIngressos";
            this.Text = "FormIngressos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbShows;
        private System.Windows.Forms.ComboBox cmbTipoIngresso;
        private System.Windows.Forms.Label lblVendaIngressos;
        private System.Windows.Forms.Label lblSelecionarShow;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblComprador;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtComprador;
        private System.Windows.Forms.TextBox txtPreco;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblPreço;
        private System.Windows.Forms.Button btnVender;
        private System.Windows.Forms.Button btnContinuar2;
    }
}