using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TechFix.Models;
using TechFix.Data;

namespace TechFix.VIews
{
    public partial class frmCadastroCliente : Form
    {
        public frmCadastroCliente()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string nomeDigitado = txtNome.Text;
            string telDigitado = txtTelefone.Text;
            string cpfDigitado = txtCPF.Text;

            if (nomeDigitado == "" || cpfDigitado == "")
            {
                MessageBox.Show("Preencha o nome e o CPF!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Cliente novoCliente = new Cliente(nomeDigitado, telDigitado, cpfDigitado);
            MessageBox.Show($"Cliente {novoCliente.Nome} salvo na memória com sucesso!", "TechFix");

            txtNome.Clear();
            txtTelefone.Clear();
            txtCPF.Clear();
            txtNome.Focus();
        }
    }
}
