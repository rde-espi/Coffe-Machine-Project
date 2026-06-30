using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//projeto original

namespace Coffe_Machine_Project
{
    public partial class Gerir_Dados : Form
    {
        float media;
        byte notaNova;
        List<Alunos> alunos;//referência para lista de alunos 
        public Gerir_Dados(ref List<Alunos>aluno)
        {
            InitializeComponent();
            alunos = aluno;//fica com a lista passada como parâmetro
        }
        private void IniciarListView()
        {
            lst_dadosAlunos.Columns.Clear();//limpa os cabeçalhos
            lst_dadosAlunos.View = View.Details;//ver os itens em tabela
            lst_dadosAlunos.GridLines= true;
            lst_dadosAlunos.FullRowSelect = true;//permite selecionar a linha toda
                                                 //define os cabeçalhos
            lst_dadosAlunos.Columns.Add("Nome", 220, HorizontalAlignment.Left);
            lst_dadosAlunos.Columns.Add("Número", 70, HorizontalAlignment.Center);
            lst_dadosAlunos.Columns.Add("Nota", 90, HorizontalAlignment.Center);
        }
        private void PreencherLista()
        {
            for (int i = 0; i < alunos.Count; i++)
            {
                string[] aluns=
                {
                    alunos[i].Nome,
                    alunos[i].Num.ToString(),
                    alunos[i].Nota.ToString(),
                };
                lst_dadosAlunos.Items.Add(new ListViewItem(aluns));
            }
        }


        private void button1_Click(object sender, EventArgs e)//lista os alunos
        {
            lst_dadosAlunos.Clear();
            IniciarListView();
            PreencherLista();
            for (int i = 0; i < alunos.Count; i++)
            {
                media += alunos[i].Nota;
            }
            lbl_media.Text=(media/alunos.Count).ToString();
        }

        private void btn_procurar_Click(object sender, EventArgs e)
        {
            if (txt_nomeProcurar.Text.Length == 0)//verifica se algo foi escrito para pesquisa
            {
                MessageBox.Show("Digite o nome a procurar...");
                txt_nomeProcurar.Focus();
                return;
            }
            foreach (ListViewItem item in lst_dadosAlunos.Items)
            {
                if (item.SubItems[0].Text.ToLower().Contains(txt_nomeProcurar.Text.ToLower()))
                {
                    lst_dadosAlunos.Focus();   // Realça a linha selecionada
                    item.Selected = true;
                    lst_dadosAlunos.TopItem = item;
                    txt_nomeProcurar.ResetText();
                    return;
                }
            }
        }

        private void btn_remover_Click(object sender, EventArgs e)
        {
            if (lst_dadosAlunos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione a pessoa a remover...");
                return;
            }
            ListViewItem item = lst_dadosAlunos.SelectedItems[0];  // Obtem o item selecionado
            alunos.RemoveAt(item.Index);                           // Remove a pessoa da lista de pessoas através do indice 
            lst_dadosAlunos.Items.Remove(item);
        }

        private void btn_alterar_Click(object sender, EventArgs e)
        {
            if (lst_dadosAlunos.SelectedItems.Count == 0)//verifica se ja tem o aluno selecionado
            {
                MessageBox.Show("Selecione o aluno para editar as informações");
                return;
            }
            if (txt_notaNova.Text.Length==0)//verifica a existencia de uma nova nota
            {
                MessageBox.Show("Não pode alterar uma nota sem indicar outra");
                return;
            }
            notaNova = Convert.ToByte(txt_notaNova.Text);
            ListViewItem item = lst_dadosAlunos.SelectedItems[0];  // Obtem o item selecionado
            // Altera a nota no subitem que tem o focus (índice 2 corresponde a nota)
             alunos[item.Index].Nota = Convert.ToByte(notaNova);
            lst_dadosAlunos.FocusedItem.SubItems[2].Text = notaNova.ToString();
            // Atualizar a lista de alunos de acordo com a alteração na listView
           
            LimparCaixasDeTexto();
        }

        private void btn_adicionar_Click(object sender, EventArgs e)
        {
            if (txt_nomeProcurar.Text == "" || txt_numAluno.Text == "" || txt_notaNova.Text == "")
            {
                MessageBox.Show("Obrigatório preencher todos os campos da pessoa a adicionar...");
                return;
            }
            string[] alum =
            {
                txt_nomeProcurar.Text,
                txt_numAluno.Text,
                txt_notaNova.Text
            };
            lst_dadosAlunos.Items.Add(new ListViewItem(alum));
            Alunos aluno = new Alunos(txt_nomeProcurar.Text, Convert.ToByte(txt_numAluno.Text), Convert.ToByte(txt_notaNova.Text));
            alunos.Add(aluno);
            LimparCaixasDeTexto();
        }

        private void btn_terminar_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(saveFileDialog1.FileName, FileMode.Create);
                StreamWriter sw = new StreamWriter(fs);
                // Percorrer toda a lista de alunos
                foreach (Alunos alum in alunos)
                {
                    sw.WriteLine(alum.Nome);
                    sw.WriteLine(alum.Num.ToString());
                    sw.WriteLine(alum.Nota.ToString());
                }
                sw.Close();
            }
            else
                MessageBox.Show("Erro na escrita do ficheiro...");
            Close();
        }

        private void txt_nomeProcurar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (!Regex.IsMatch(txt_nomeProcurar.Text, @"^[a-zà-úA-ZÀ-Ú-'\s]+$"))
                {
                    MessageBox.Show("Entrada Inválida...");
                    return;
                }
                txt_numAluno.Focus();
                e.Handled = true;
            }
        }

        private void txt_numAluno_KeyPress(object sender, KeyPressEventArgs e)
        {
            byte nota;
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (txt_numAluno.Text.Length == 0)
                {
                    MessageBox.Show("Obrigatório preencher o campo número de aluno");
                    return;
                }
                if (!byte.TryParse(txt_numAluno.Text, out nota) || nota > 20)
                {
                    MessageBox.Show("Entrada inválida!...");
                    txt_numAluno.ResetText();
                    return;
                }
                txt_notaNova.Focus();
                e.Handled = true;
            }
        }

        private void txt_notaNova_KeyPress(object sender, KeyPressEventArgs e)
        {
            byte numAluno;
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (txt_numAluno.Text.Length == 0)
                {
                    MessageBox.Show("Obrigatório preencher o campo idade...");
                    return;
                }
                if (!byte.TryParse(txt_numAluno.Text, out numAluno))
                {
                    MessageBox.Show("Entrada inválida!...");
                    txt_numAluno.ResetText();
                    return;
                }
                e.Handled = true;
            }
        }
     
        private void LimparCaixasDeTexto()
        {
            txt_nomeProcurar.ResetText();
            txt_notaNova.ResetText();
            txt_numAluno.ResetText();
        }
    }
}
