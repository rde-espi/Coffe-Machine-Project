using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Coffe_Machine_Project
{
    public partial class Inserir_Dados : Form
    {
        List<Alunos> alunos = null;
        public Inserir_Dados(ref List<Alunos>alunos_List)
        {
            InitializeComponent();
            alunos = alunos_List;
            btn_inserirDados.Enabled = false;
            txt_NumAluno.Enabled = false;
            txt_nota.Enabled = false;
            txt_turma.Enabled = false;
        }

        private void button1_MouseEnter(object sender, EventArgs e)//sinaliza qual botão esta selecionado
        {
            Button btn = sender as Button;
            btn.BackColor = Color.Goldenrod;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = Color.LightSkyBlue;
            btn.ForeColor = Color.Black;
        }

        private void txt_nome_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar==(char)Keys.Enter)//resposta a tecla enter
            {
                if(txt_nome.Text.Length==0)//Caso o campo esteja vazio apresenta messagem de erro
                {
                    MessageBox.Show("Obrigatório preencher nome");
                    return;
                }
                if (!Regex.IsMatch(txt_nome.Text, @"^[a-zà-úA-ZÀ-Ú-'\s]+$"))//garante a entrada de apenas letras
                {
                    MessageBox.Show("Entrada Inválida...");
                    txt_nome.ResetText();
                    //txt_Nome.Focus();
                    return;
                }
                txt_NumAluno.Enabled = true;
                txt_NumAluno.Focus();
            }
        }

        private void txt_NumAluno_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)//resposta a tecla enter
            {
                if (txt_NumAluno.Text.Length == 0)//Caso o campo esteja vazio apresenta messagem de erro
                {
                    MessageBox.Show("Obrigatório indicar o número do aluno");
                    return;
                }
                if (!Regex.IsMatch(txt_NumAluno.Text, @"^[0-9]+$"))//garante a entrada de somente números
                {
                    MessageBox.Show("Entrada Inválida...");
                    txt_NumAluno.ResetText();
                    return;
                }
                txt_nota.Enabled = true;
                txt_nota.Focus();
            }
        }

        private void txt_nota_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar==(char)Keys.Enter)
            {
                if(txt_nota.Text.Length==0)//garante que o campo é preenchido
                {
                    MessageBox.Show("Obrigatório indicar nota a atribuir");
                    return;
                }
                if (!Regex.IsMatch(txt_nota.Text, @"^[0-9]+$"))//garante que somente números é introduzidop
                {
                    MessageBox.Show("Entrada Inválida...");
                    txt_nota.ResetText();
                    return;
                }
                txt_turma.Enabled = true;
                txt_turma.Focus();
            }
        }

        private void txt_turma_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar==(char)Keys.Enter)
            {
                if(txt_turma.Text.Length==0)
                {
                    MessageBox.Show("Obrigatório indicar nota a atribuir");
                    return;
                }
                btn_inserirDados.Enabled = true;
                btn_inserirDados.Focus();
            }
        }

        private void btn_inserirDados_Click(object sender, EventArgs e)
        {
            Alunos aluno = new Alunos();// Intancia os dados do aluno 
            //preenche os dados dos alunos
            aluno.Nome = txt_nome.Text;
            aluno.Num = Convert.ToByte(txt_NumAluno.Text);
            aluno.Nota = Convert.ToByte(txt_nota.Text);
            //adiciona o aluno a lista de alunos
            alunos.Add(aluno);
            LimparTXT();
        }
        private void LimparTXT()//Limpa todas a caixas de texto e desativa o botao inserir
        {
            txt_nome.ResetText();
            txt_nota.ResetText();
            txt_NumAluno.ResetText();
            txt_turma.ResetText();
            txt_NumAluno.Enabled = false;
            txt_nota.Enabled = false;
            txt_turma.Enabled = false;
            btn_inserirDados.Enabled = false;
            txt_nome.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
