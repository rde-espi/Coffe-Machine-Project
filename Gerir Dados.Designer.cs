namespace Coffe_Machine_Project
{
    partial class Gerir_Dados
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_terminar = new System.Windows.Forms.Button();
            this.btn_adicionar = new System.Windows.Forms.Button();
            this.btn_alterar = new System.Windows.Forms.Button();
            this.btn_remover = new System.Windows.Forms.Button();
            this.btn_procurar = new System.Windows.Forms.Button();
            this.btn_listar = new System.Windows.Forms.Button();
            this.lst_dadosAlunos = new System.Windows.Forms.ListView();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_nomeProcurar = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_notaNova = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_numAluno = new System.Windows.Forms.TextBox();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_media = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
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
            this.label1.Size = new System.Drawing.Size(674, 64);
            this.label1.TabIndex = 2;
            this.label1.Text = "Gerir Dados dos Alunos";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_terminar);
            this.panel1.Controls.Add(this.btn_adicionar);
            this.panel1.Controls.Add(this.btn_alterar);
            this.panel1.Controls.Add(this.btn_remover);
            this.panel1.Controls.Add(this.btn_procurar);
            this.panel1.Controls.Add(this.btn_listar);
            this.panel1.Location = new System.Drawing.Point(0, 64);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(186, 350);
            this.panel1.TabIndex = 3;
            // 
            // btn_terminar
            // 
            this.btn_terminar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_terminar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_terminar.FlatAppearance.BorderSize = 2;
            this.btn_terminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_terminar.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_terminar.Location = new System.Drawing.Point(3, 293);
            this.btn_terminar.Name = "btn_terminar";
            this.btn_terminar.Size = new System.Drawing.Size(177, 52);
            this.btn_terminar.TabIndex = 19;
            this.btn_terminar.Text = "Terminar";
            this.btn_terminar.UseVisualStyleBackColor = false;
            this.btn_terminar.Click += new System.EventHandler(this.btn_terminar_Click);
            // 
            // btn_adicionar
            // 
            this.btn_adicionar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_adicionar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_adicionar.FlatAppearance.BorderSize = 2;
            this.btn_adicionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_adicionar.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_adicionar.Location = new System.Drawing.Point(3, 235);
            this.btn_adicionar.Name = "btn_adicionar";
            this.btn_adicionar.Size = new System.Drawing.Size(177, 52);
            this.btn_adicionar.TabIndex = 18;
            this.btn_adicionar.Text = "Adicionar";
            this.btn_adicionar.UseVisualStyleBackColor = false;
            this.btn_adicionar.Click += new System.EventHandler(this.btn_adicionar_Click);
            // 
            // btn_alterar
            // 
            this.btn_alterar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_alterar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_alterar.FlatAppearance.BorderSize = 2;
            this.btn_alterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_alterar.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_alterar.Location = new System.Drawing.Point(3, 177);
            this.btn_alterar.Name = "btn_alterar";
            this.btn_alterar.Size = new System.Drawing.Size(177, 52);
            this.btn_alterar.TabIndex = 17;
            this.btn_alterar.Text = "Alterar";
            this.btn_alterar.UseVisualStyleBackColor = false;
            this.btn_alterar.Click += new System.EventHandler(this.btn_alterar_Click);
            // 
            // btn_remover
            // 
            this.btn_remover.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_remover.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_remover.FlatAppearance.BorderSize = 2;
            this.btn_remover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_remover.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_remover.Location = new System.Drawing.Point(3, 119);
            this.btn_remover.Name = "btn_remover";
            this.btn_remover.Size = new System.Drawing.Size(177, 52);
            this.btn_remover.TabIndex = 16;
            this.btn_remover.Text = "Remover";
            this.btn_remover.UseVisualStyleBackColor = false;
            this.btn_remover.Click += new System.EventHandler(this.btn_remover_Click);
            // 
            // btn_procurar
            // 
            this.btn_procurar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_procurar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_procurar.FlatAppearance.BorderSize = 2;
            this.btn_procurar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_procurar.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_procurar.Location = new System.Drawing.Point(3, 61);
            this.btn_procurar.Name = "btn_procurar";
            this.btn_procurar.Size = new System.Drawing.Size(177, 52);
            this.btn_procurar.TabIndex = 15;
            this.btn_procurar.Text = "Procurar";
            this.btn_procurar.UseVisualStyleBackColor = false;
            this.btn_procurar.Click += new System.EventHandler(this.btn_procurar_Click);
            // 
            // btn_listar
            // 
            this.btn_listar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_listar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_listar.FlatAppearance.BorderSize = 2;
            this.btn_listar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_listar.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_listar.Location = new System.Drawing.Point(3, 3);
            this.btn_listar.Name = "btn_listar";
            this.btn_listar.Size = new System.Drawing.Size(177, 52);
            this.btn_listar.TabIndex = 14;
            this.btn_listar.Text = "Listar";
            this.btn_listar.UseVisualStyleBackColor = false;
            this.btn_listar.Click += new System.EventHandler(this.button1_Click);
            // 
            // lst_dadosAlunos
            // 
            this.lst_dadosAlunos.Location = new System.Drawing.Point(186, 64);
            this.lst_dadosAlunos.Name = "lst_dadosAlunos";
            this.lst_dadosAlunos.Size = new System.Drawing.Size(486, 248);
            this.lst_dadosAlunos.TabIndex = 4;
            this.lst_dadosAlunos.UseCompatibleStateImageBehavior = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(186, 315);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 26);
            this.label2.TabIndex = 5;
            this.label2.Text = "Nome:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_nomeProcurar
            // 
            this.txt_nomeProcurar.Location = new System.Drawing.Point(261, 315);
            this.txt_nomeProcurar.Name = "txt_nomeProcurar";
            this.txt_nomeProcurar.Size = new System.Drawing.Size(164, 23);
            this.txt_nomeProcurar.TabIndex = 6;
            this.txt_nomeProcurar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_nomeProcurar_KeyPress);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(186, 350);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 26);
            this.label3.TabIndex = 7;
            this.label3.Text = "Nota:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_notaNova
            // 
            this.txt_notaNova.Location = new System.Drawing.Point(261, 350);
            this.txt_notaNova.Name = "txt_notaNova";
            this.txt_notaNova.Size = new System.Drawing.Size(164, 23);
            this.txt_notaNova.TabIndex = 8;
            this.txt_notaNova.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_notaNova_KeyPress);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(479, 315);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 26);
            this.label4.TabIndex = 9;
            this.label4.Text = "Número";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_numAluno
            // 
            this.txt_numAluno.Location = new System.Drawing.Point(554, 315);
            this.txt_numAluno.Name = "txt_numAluno";
            this.txt_numAluno.Size = new System.Drawing.Size(100, 23);
            this.txt_numAluno.TabIndex = 10;
            this.txt_numAluno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_numAluno_KeyPress);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(479, 350);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 26);
            this.label5.TabIndex = 11;
            this.label5.Text = "Média:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_media
            // 
            this.lbl_media.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lbl_media.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_media.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_media.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.lbl_media.Location = new System.Drawing.Point(554, 350);
            this.lbl_media.Name = "lbl_media";
            this.lbl_media.Size = new System.Drawing.Size(100, 26);
            this.lbl_media.TabIndex = 12;
            this.lbl_media.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Gerir_Dados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(674, 421);
            this.Controls.Add(this.lbl_media);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_numAluno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_notaNova);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_nomeProcurar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lst_dadosAlunos);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Name = "Gerir_Dados";
            this.Text = "Gerir_Dados";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Panel panel1;
        private ListView lst_dadosAlunos;
        private Button btn_terminar;
        private Button btn_adicionar;
        private Button btn_alterar;
        private Button btn_remover;
        private Button btn_procurar;
        private Button btn_listar;
        private Label label2;
        private TextBox txt_nomeProcurar;
        private Label label3;
        private TextBox txt_notaNova;
        private Label label4;
        private TextBox txt_numAluno;
        private SaveFileDialog saveFileDialog1;
        private Label label5;
        private Label lbl_media;
    }
}