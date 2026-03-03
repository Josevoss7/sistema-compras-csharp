namespace SistemaComprasApp.Models
{
    public class ItemRequisicao
    {
        public Produto Produto { get; set; } = new Produto();
        public int Quantidade { get; set; }

        public decimal Subtotal => Produto.Preco * Quantidade;
    }
}