namespace Coffe_Machine_Project
{
    partial class Inserir_Dados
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
            this.lbl_nome = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_nome = new System.Windows.Forms.TextBox();
            this.txt_NumAluno = new System.Windows.Forms.TextBox();
            this.txt_nota = new System.Windows.Forms.TextBox();
            this.txt_turma = new System.Windows.Forms.TextBox();
            this.btn_inserirDados = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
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
            this.label1.Size = new System.Drawing.Size(417, 64);
            this.label1.TabIndex = 2;
            this.label1.Text = "Inserir  Dados dos Alunos";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_nome
            // 
            this.lbl_nome.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lbl_nome.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbl_nome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_nome.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.lbl_nome.Location = new System.Drawing.Point(0, 77);
            this.lbl_nome.Name = "lbl_nome";
            this.lbl_nome.Size = new System.Drawing.Size(147, 53);
            this.lbl_nome.TabIndex = 4;
            this.lbl_nome.Text = "Nome:";
            this.lbl_nome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(0, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 53);
            this.label2.TabIndex = 5;
            this.label2.Text = "Nº de Aluno:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(0, 219);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 53);
            this.label3.TabIndex = 6;
            this.label3.Text = "Nota:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(0, 290);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 53);
            this.label4.TabIndex = 7;
            this.label4.Text = "Turma:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_nome
            // 
            this.txt_nome.BackColor = System.Drawing.Color.Silver;
            this.txt_nome.Location = new System.Drawing.Point(153, 92);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(256, 23);
            this.txt_nome.TabIndex = 8;
            this.txt_nome.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_nome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_nome_KeyPress);
            // 
            // txt_NumAluno
            // 
            this.txt_NumAluno.BackColor = System.Drawing.Color.Silver;
            this.txt_NumAluno.Location = new System.Drawing.Point(153, 163);
            this.txt_NumAluno.Name = "txt_NumAluno";
            this.txt_NumAluno.Size = new System.Drawing.Size(256, 23);
            this.txt_NumAluno.TabIndex = 9;
            this.txt_NumAluno.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_NumAluno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_NumAluno_KeyPress);
            // 
            // txt_nota
            // 
            this.txt_nota.BackColor = System.Drawing.Color.Silver;
            this.txt_nota.Location = new System.Drawing.Point(153, 234);
            this.txt_nota.Name = "txt_nota";
            this.txt_nota.Size = new System.Drawing.Size(256, 23);
            this.txt_nota.TabIndex = 10;
            this.txt_nota.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_nota.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_nota_KeyPress);
            // 
            // txt_turma
            // 
            this.txt_turma.BackColor = System.Drawing.Color.Silver;
            this.txt_turma.Location = new System.Drawing.Point(153, 305);
            this.txt_turma.Name = "txt_turma";
            this.txt_turma.Size = new System.Drawing.Size(256, 23);
            this.txt_turma.TabIndex = 11;
            this.txt_turma.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_turma.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_turma_KeyPress);
            // 
            // btn_inserirDados
            // 
            this.btn_inserirDados.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_inserirDados.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_inserirDados.FlatAppearance.BorderSize = 2;
            this.btn_inserirDados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_inserirDados.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.btn_inserirDados.Location = new System.Drawing.Point(12, 362);
            this.btn_inserirDados.Name = "btn_inserirDados";
            this.btn_inserirDados.Size = new System.Drawing.Size(177, 52);
            this.btn_inserirDados.TabIndex = 12;
            this.btn_inserirDados.Text = "Inserir Dados";
            this.btn_inserirDados.UseVisualStyleBackColor = false;
            this.btn_inserirDados.Click += new System.EventHandler(this.btn_inserirDados_Click);
            this.btn_inserirDados.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.btn_inserirDados.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button1.FlatAppearance.BorderSize = 2;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Mongolian Baiti", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point);
            this.button1.Location = new System.Drawing.Point(232, 362);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(177, 52);
            this.button1.TabIndex = 13;
            this.button1.Text = "Terminar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.button1.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // Inserir_Dados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(417, 417);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btn_inserirDados);
            this.Controls.Add(this.txt_turma);
            this.Controls.Add(this.txt_nota);
            this.Controls.Add(this.txt_NumAluno);
            this.Controls.Add(this.txt_nome);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_nome);
            this.Controls.Add(this.label1);
            this.Name = "Inserir_Dados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestão de Dados de Aunos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label lbl_nome;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txt_nome;
        private TextBox txt_NumAluno;
        private TextBox txt_nota;
        private TextBox txt_turma;
        private Button btn_inserirDados;
        private Button button1;
    }
}