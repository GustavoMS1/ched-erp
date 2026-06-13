using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChedERP.Entities {
    public class Receita {
        public string Nome { get; set; }
        public int Rendimento { get; set; }
        public List<ItemReceita> Itens { get; set; } = new List<ItemReceita>();

        public Receita() {
        }

        public Receita(string nome, int rendimento) {
            Nome = nome;
            Rendimento = rendimento;
        }

        public decimal CalcularCustoTotal() {

            decimal total = 0;

            foreach (ItemReceita item in Itens) {
                total += item.Ingrediente.CustoUnitario * item.QuantidadeUsada;

            }
            return total;
        }
    }
}
