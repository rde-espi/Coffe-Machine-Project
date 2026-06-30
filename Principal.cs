using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coffe_Machine_Project
{
    public partial class Principal : Form
    {
        List<Alunos> alunos = new List<Alunos>();
        public Principal()
        {
            InitializeComponent();
        }

        private void btn_gerirDados_MouseEnter(object sender, EventArgs e)
            //Muda a cor de fundo quando selecionado pelo rato
        {
            Button btn = sender as Button;
            btn.BackColor = Color.Goldenrod;
            
        }

        private void btn_terminar_MouseLeave(object sender, EventArgs e)
            //devolve a cor inicial ao botão
        {
            Button btn = sender as Button;
            btn.BackColor = Color.LightSkyBlue;
            btn.ForeColor = Color.Black;
        }

        private void btn_inserirDados_Click(object sender, EventArgs e)
        {
            Inserir_Dados inserir = new Inserir_Dados(ref alunos);
            inserir.ShowDialog();
        }

        //private void btn_gerirDados_Click(object sender, EventArgs e)
        //{
        //    Gerir_Dados gerirDados = new Gerir_Dados(ref alunos);
        //    gerirDados.ShowDialog();
        //}

        private void btn_lerFicheiro_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open);
                StreamReader sr = new StreamReader(fs);

                while (!sr.EndOfStream)
                {
                    // Instancia um objeto aluno
                    Alunos alum = new Alunos();
                    alum.Nome = sr.ReadLine();
                    alum.Num = Convert.ToByte(sr.ReadLine());
                    alum.Nota = Convert.ToByte(sr.ReadLine());
                    // Adiciona o aluno à lista
                    alunos.Add(alum);
                }
                sr.Close();
            }
            else
                MessageBox.Show("Erro na leitura do ficheiro...");
        }

        private void btn_salvarFicheiro_Click(object sender, EventArgs e)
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
        }

        private void btn_terminar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_gerirDados_Click_1(object sender, EventArgs e)
        {
            Gerir_Dados gerirDados = new Gerir_Dados(ref alunos);
            gerirDados.ShowDialog();
        }
    }
    
}
