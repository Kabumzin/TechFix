using TechFix.VIews;
using TechFix.Models;

namespace TechFix
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnNovoCliente_Click(object sender, EventArgs e)
        {
            frmCadastroCliente telaCadastro = new frmCadastroCliente();
            telaCadastro.ShowDialog();
        }

        private void btnListar_Click_1(object sender, EventArgs e)
        {
            frmListarClientes tela = new frmListarClientes();
            tela.ShowDialog();
        }
    }
}
