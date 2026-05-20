using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechFix.Models;

namespace TechFix.Data
{
    public static class MemoriaTemporaria
    {
        public static List<Cliente> Clientes = new List<Cliente>();

        public static List<Equipamento> Equipamentos = new List<Equipamento>();

        public static List<OrdemServico> OrdensServico = new List<OrdemServico>();
    }
}
