using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChedERP.Entities {
    public class ItemReceita {
        public Ingrediente Ingrediente { get; set; }

        public decimal QuantidadeUsada { get; set; }

        public ItemReceita() {
        }

        public ItemReceita(Ingrediente ingrediente, decimal quantidadeUsada) {
            Ingrediente = ingrediente;
            QuantidadeUsada = quantidadeUsada;
        }
    }
}
