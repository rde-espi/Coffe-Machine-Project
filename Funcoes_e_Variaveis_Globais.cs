using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coffe_Machine_Project
{
    //Armazena todas as funçoes e variaveis que precisam ser acessadas por mais que um form
    public static class Funcoes_e_Variaveis_Globais
    {
       public static decimal saldo=0;
       public static int moedaCinco, moedaDez, moedaVinte, moedaCinquenta, moedaUm, moedaDois;
    }
    public class Alunos
    {
        // Auto-Property
        public string Nome { get; set; }
        public byte Num { get; set; }
        public byte Nota { get; set; }
        //public string Turma { get; set; }

        // Construtor sem parâmetros
        public Alunos() { }

        // Construtor parametrizado
        public Alunos(string nom, byte num, byte nota)
        {
            Nome = nom;
            Num = num;
            Nota = nota;
        }
    }
}
