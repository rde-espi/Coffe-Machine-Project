namespace Coffe_Machine_Project
{
    partial class Principal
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_gerirDados = new System.Windows.Forms.Button();
            this.btn_terminar = new System.Windows.Forms.Button();
            this.btn_salvarFicheiro = new System.Windows.Forms.Button();
            this.btn_lerFicheiro = new System.Windows.Forms.Button();
            this.btn_inserirDados = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.Controls.Add(this.btn_gerirDados);
            this.panel1.Controls.Add(this.btn_terminar);
            this.panel1.Controls.Add(this.btn_salvarFicheiro);
            this.panel1.Controls.Add(this.btn_lerFicheiro);
            this.panel1.Controls.Add(this.btn_inserirDados);
            this.panel1.Location = new System.Drawing.Point(0, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(240, 310);
            this.panel1.TabIndex = 0;
            // 
            // btn_gerirDados
            // 
            this.btn_gerirDados.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_gerirDados.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_gerirDados.FlatAppearance.BorderSize = 2;
            this.btn_gerirDados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_gerirDados.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_gerirDados.Location = new System.Drawing.Point(6, 70);
            this.btn_gerirDados.Name = "btn_gerirDados";
            this.btn_gerirDados.Size = new System.Drawing.Size(224, 52);
            this.btn_gerirDados.TabIndex = 4;
            this.btn_gerirDados.Text = "Gerir Dados";
            this.btn_gerirDados.UseVisualStyleBackColor = false;
            this.btn_gerirDados.Click += new System.EventHandler(this.btn_gerirDados_Click_1);
            this.btn_gerirDados.MouseEnter += new System.EventHandler(this.btn_gerirDados_MouseEnter);
            this.btn_gerirDados.MouseLeave += new System.EventHandler(this.btn_terminar_MouseLeave);
            // 
            // btn_terminar
            // 
            this.btn_terminar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_terminar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_terminar.FlatAppearance.BorderSize = 2;
            this.btn_terminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_terminar.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_terminar.Location = new System.Drawing.Point(6, 244);
            this.btn_terminar.Name = "btn_terminar";
            this.btn_terminar.Size = new System.Drawing.Size(224, 52);
            this.btn_terminar.TabIndex = 3;
            this.btn_terminar.Text = "Terminar";
            this.btn_terminar.UseVisualStyleBackColor = false;
            this.btn_terminar.Click += new System.EventHandler(this.btn_terminar_Click);
            this.btn_terminar.MouseEnter += new System.EventHandler(this.btn_gerirDados_MouseEnter);
            this.btn_terminar.MouseLeave += new System.EventHandler(this.btn_terminar_MouseLeave);
            // 
            // btn_salvarFicheiro
            // 
            this.btn_salvarFicheiro.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_salvarFicheiro.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_salvarFicheiro.FlatAppearance.BorderSize = 2;
            this.btn_salvarFicheiro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_salvarFicheiro.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_salvarFicheiro.Location = new System.Drawing.Point(6, 186);
            this.btn_salvarFicheiro.Name = "btn_salvarFicheiro";
            this.btn_salvarFicheiro.Size = new System.Drawing.Size(224, 52);
            this.btn_salvarFicheiro.TabIndex = 2;
            this.btn_salvarFicheiro.Text = "Salvar Ficheiro";
            this.btn_salvarFicheiro.UseVisualStyleBackColor = false;
            this.btn_salvarFicheiro.Click += new System.EventHandler(this.btn_salvarFicheiro_Click);
            this.btn_salvarFicheiro.MouseEnter += new System.EventHandler(this.btn_gerirDados_MouseEnter);
            this.btn_salvarFicheiro.MouseLeave += new System.EventHandler(this.btn_terminar_MouseLeave);
            // 
            // btn_lerFicheiro
            // 
            this.btn_lerFicheiro.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_lerFicheiro.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_lerFicheiro.FlatAppearance.BorderSize = 2;
            this.btn_lerFicheiro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_lerFicheiro.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_lerFicheiro.Location = new System.Drawing.Point(6, 128);
            this.btn_lerFicheiro.Name = "btn_lerFicheiro";
            this.btn_lerFicheiro.Size = new System.Drawing.Size(224, 52);
            this.btn_lerFicheiro.TabIndex = 1;
            this.btn_lerFicheiro.Text = "Ler Ficheiro";
            this.btn_lerFicheiro.UseVisualStyleBackColor = false;
            this.btn_lerFicheiro.Click += new System.EventHandler(this.btn_lerFicheiro_Click);
            this.btn_lerFicheiro.MouseEnter += new System.EventHandler(this.btn_gerirDados_MouseEnter);
            this.btn_lerFicheiro.MouseLeave += new System.EventHandler(this.btn_terminar_MouseLeave);
            // 
            // btn_inserirDados
            // 
            this.btn_inserirDados.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_inserirDados.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_inserirDados.FlatAppearance.BorderSize = 2;
            this.btn_inserirDados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_inserirDados.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_inserirDados.Location = new System.Drawing.Point(6, 12);
            this.btn_inserirDados.Name = "btn_inserirDados";
            this.btn_inserirDados.Size = new System.Drawing.Size(224, 52);
            this.btn_inserirDados.TabIndex = 0;
            this.btn_inserirDados.Text = "Inserir Dados";
            this.btn_inserirDados.UseVisualStyleBackColor = false;
            this.btn_inserirDados.Click += new System.EventHandler(this.btn_inserirDados_Click);
            this.btn_inserirDados.MouseEnter += new System.EventHandler(this.btn_gerirDados_MouseEnter);
            this.btn_inserirDados.MouseLeave += new System.EventHandler(this.btn_terminar_MouseLeave);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(543, 64);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gestão de  Dados dos Alunos";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Coffe_Machine_Project.Properties.Resources.gestao_dados;
            this.pictureBox1.Location = new System.Drawing.Point(232, 64);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(311, 312);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(543, 374);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Principal";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Button btn_gerirDados;
        private Button btn_terminar;
        private Button btn_salvarFicheiro;
        private Button btn_lerFicheiro;
        private Button btn_inserirDados;
        private Label label1;
        private PictureBox pictureBox1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}