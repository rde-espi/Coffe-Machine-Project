namespace Coffe_Machine_Project
{
    public partial class btn_projeto_maquinaCafe : Form
    {
        public btn_projeto_maquinaCafe()
        {
            InitializeComponent();
        }

        private void btn_coffeMachine_Click(object sender, EventArgs e)
        {
            Maquina_de_Cafe Maquina = new Maquina_de_Cafe();
            Maquina.ShowDialog();
        }

        private void btn_gestaoTurma_Click(object sender, EventArgs e)
        {
            Principal principal = new Principal();
            principal.ShowDialog();
        }
    }
}