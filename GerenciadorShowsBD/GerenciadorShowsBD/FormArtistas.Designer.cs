namespace GerenciadorShowsBD
{
    partial class FormArtistas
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
            this.lblArtistas = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtCache = new System.Windows.Forms.TextBox();
            this.txtDocumento = new System.Windows.Forms.TextBox();
            this.txtEstiloMusical = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblCache = new System.Windows.Forms.Label();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.lblEstiloMusical = new System.Windows.Forms.Label();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.lstArtistas = new System.Windows.Forms.ListBox();
            this.btnContinuar1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblArtistas
            // 
            this.lblArtistas.AutoSize = true;
            this.lblArtistas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblArtistas.Font = new System.Drawing.Font("Britannic Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArtistas.ForeColor = System.Drawing.Color.LavenderBlush;
            this.lblArtistas.Location = new System.Drawing.Point(46, 9);
            this.lblArtistas.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblArtistas.Name = "lblArtistas";
            this.lblArtistas.Size = new System.Drawing.Size(370, 33);
            this.lblArtistas.TabIndex = 0;
            this.lblArtistas.Text = "Gerenciamento De Artistas";
            this.lblArtistas.Click += new System.EventHandler(this.lblArtistas_Click);
            // 
            // txtNome
            // 
            this.txtNome.BackColor = System.Drawing.Color.White;
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNome.Location = new System.Drawing.Point(157, 75);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(311, 30);
            this.txtNome.TabIndex = 1;
            // 
            // txtCache
            // 
            this.txtCache.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCache.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCache.Location = new System.Drawing.Point(157, 122);
            this.txtCache.Name = "txtCache";
            this.txtCache.Size = new System.Drawing.Size(311, 30);
            this.txtCache.TabIndex = 2;
            // 
            // txtDocumento
            // 
            this.txtDocumento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDocumento.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocumento.Location = new System.Drawing.Point(157, 173);
            this.txtDocumento.Name = "txtDocumento";
            this.txtDocumento.Size = new System.Drawing.Size(311, 30);
            this.txtDocumento.TabIndex = 3;
            // 
            // txtEstiloMusical
            // 
            this.txtEstiloMusical.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEstiloMusical.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEstiloMusical.Location = new System.Drawing.Point(157, 219);
            this.txtEstiloMusical.Name = "txtEstiloMusical";
            this.txtEstiloMusical.Size = new System.Drawing.Size(311, 30);
            this.txtEstiloMusical.TabIndex = 4;
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.ForeColor = System.Drawing.Color.White;
            this.lblNome.Location = new System.Drawing.Point(12, 78);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(71, 22);
            this.lblNome.TabIndex = 5;
            this.lblNome.Text = "Nome: ";
            // 
            // lblCache
            // 
            this.lblCache.AutoSize = true;
            this.lblCache.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCache.ForeColor = System.Drawing.Color.White;
            this.lblCache.Location = new System.Drawing.Point(12, 125);
            this.lblCache.Name = "lblCache";
            this.lblCache.Size = new System.Drawing.Size(70, 22);
            this.lblCache.TabIndex = 6;
            this.lblCache.Text = "Cachê:";
            // 
            // lblDocumento
            // 
            this.lblDocumento.AutoSize = true;
            this.lblDocumento.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDocumento.ForeColor = System.Drawing.Color.White;
            this.lblDocumento.Location = new System.Drawing.Point(12, 175);
            this.lblDocumento.Name = "lblDocumento";
            this.lblDocumento.Size = new System.Drawing.Size(115, 22);
            this.lblDocumento.TabIndex = 7;
            this.lblDocumento.Text = "Documento:";
            this.lblDocumento.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblEstiloMusical
            // 
            this.lblEstiloMusical.AutoSize = true;
            this.lblEstiloMusical.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstiloMusical.ForeColor = System.Drawing.Color.White;
            this.lblEstiloMusical.Location = new System.Drawing.Point(12, 222);
            this.lblEstiloMusical.Name = "lblEstiloMusical";
            this.lblEstiloMusical.Size = new System.Drawing.Size(139, 22);
            this.lblEstiloMusical.TabIndex = 8;
            this.lblEstiloMusical.Text = "Estilo Musical:";
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.LavenderBlush;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.btnSalvar.Location = new System.Drawing.Point(383, 267);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(85, 30);
            this.btnSalvar.TabIndex = 9;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // lstArtistas
            // 
            this.lstArtistas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstArtistas.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstArtistas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.lstArtistas.FormattingEnabled = true;
            this.lstArtistas.ItemHeight = 22;
            this.lstArtistas.Location = new System.Drawing.Point(529, 191);
            this.lstArtistas.Name = "lstArtistas";
            this.lstArtistas.Size = new System.Drawing.Size(288, 178);
            this.lstArtistas.TabIndex = 10;
            // 
            // btnContinuar1
            // 
            this.btnContinuar1.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContinuar1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.btnContinuar1.Location = new System.Drawing.Point(729, 410);
            this.btnContinuar1.Name = "btnContinuar1";
            this.btnContinuar1.Size = new System.Drawing.Size(141, 31);
            this.btnContinuar1.TabIndex = 11;
            this.btnContinuar1.Text = "Continuar ➤";
            this.btnContinuar1.UseVisualStyleBackColor = true;
            this.btnContinuar1.Click += new System.EventHandler(this.btnContinuar1_Click);
            // 
            // FormArtistas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(21F, 44F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(19)))), ((int)(((byte)(51)))));
            this.ClientSize = new System.Drawing.Size(882, 453);
            this.Controls.Add(this.btnContinuar1);
            this.Controls.Add(this.lstArtistas);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.lblEstiloMusical);
            this.Controls.Add(this.lblDocumento);
            this.Controls.Add(this.lblCache);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtEstiloMusical);
            this.Controls.Add(this.txtDocumento);
            this.Controls.Add(this.txtCache);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblArtistas);
            this.Font = new System.Drawing.Font("Britannic Bold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(8);
            this.Name = "FormArtistas";
            this.Text = "FormArtistas";
            this.Load += new System.EventHandler(this.FormArtistas_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblArtistas;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtCache;
        private System.Windows.Forms.TextBox txtDocumento;
        private System.Windows.Forms.TextBox txtEstiloMusical;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblCache;
        private System.Windows.Forms.Label lblDocumento;
        private System.Windows.Forms.Label lblEstiloMusical;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.ListBox lstArtistas;
        private System.Windows.Forms.Button btnContinuar1;
    }
}