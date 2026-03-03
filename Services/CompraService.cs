using System;
using System.Collections.Generic;
using System.Linq;
using SistemaComprasApp.Models;

namespace SistemaComprasApp.Services
{
    public class CompraService
    {
        private readonly List<Produto> _produtos = new();
        private readonly List<RequisicaoCompra> _requisicoes = new();

        public Produto CadastrarProduto(string nome, decimal preco)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new Exception("Nome do produto é obrigatório.");

            if (preco < 0)
                throw new Exception("Preço não pode ser negativo.");

            var produto = new Produto
            {
                Id = _produtos.Count + 1,
                Nome = nome.Trim(),
                Preco = preco
            };

            _produtos.Add(produto);
            return produto;
        }

        public List<Produto> ListarProdutos() => _produtos;

        public RequisicaoCompra CriarRequisicao()
        {
            var req = new RequisicaoCompra
            {
                Id = _requisicoes.Count + 1,
                Aprovada = false
            };

            _requisicoes.Add(req);
            return req;
        }

        public List<RequisicaoCompra> ListarRequisicoes() => _requisicoes;

        public void AdicionarItem(int requisicaoId, int produtoId, int quantidade)
        {
            var req = _requisicoes.FirstOrDefault(r => r.Id == requisicaoId)
                      ?? throw new Exception("Requisição não encontrada.");

            if (req.Aprovada)
                throw new Exception("Não é possível adicionar itens: requisição já aprovada.");

            var prod = _produtos.FirstOrDefault(p => p.Id == produtoId)
                       ?? throw new Exception("Produto não encontrado.");

            if (quantidade <= 0)
                throw new Exception("Quantidade deve ser maior que 0.");

            req.Itens.Add(new ItemRequisicao
            {
                Produto = prod,
                Quantidade = quantidade
            });
        }

        public void AprovarRequisicao(int requisicaoId)
        {
            var req = _requisicoes.FirstOrDefault(r => r.Id == requisicaoId)
                      ?? throw new Exception("Requisição não encontrada.");

            if (req.Itens.Count == 0)
                throw new Exception("Não é possível aprovar: requisição sem itens.");

            req.Aprovada = true;
        }
    }
}