using System.Collections.Generic;

namespace SistemaComprasApp.Models
{
    public class RequisicaoCompra
    {
        public int Id { get; set; }

        public List<ItemRequisicao> Itens { get; set; } = new List<ItemRequisicao>();

        public bool Aprovada { get; set; } = false;

        public decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (var item in Itens)
                total += item.Subtotal;

            return total;
        }
    }
}