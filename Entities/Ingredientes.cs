using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChedERP.Entities {
    public class Ingrediente {
        public string Nome { get; set; }

        public decimal Preco { get; set; }
        public decimal QntPacote { get; set; }

        public UnidadeMedida UnidadeMedida { get; set; }

        public Ingrediente() {
        }

        public Ingrediente(string nome, decimal qntPacote, decimal preco) {
            Nome = nome;
            QntPacote = qntPacote;
            Preco = preco;
        }

        public decimal CustoUnitario {
            get {
                return Preco / QntPacote;
            }
        }
    }
}
