using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using FarmaciaDomain;
using FarmaciaRepository.Base;
using FarmaciaRepository.Context;
using FarmaciaService.Validator;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaService
{
    public class VendaService
    {
        private readonly MyDBContext _context;
        private readonly BaseRepository<Venda> _repository;

        public VendaService(MyDBContext context)
        {
            _context = context;
            _repository = new BaseRepository<Venda>(context);
        }

        public List<Lote> ListarLotes()
        {
            return _context.Lotes
                .AsNoTracking()
                .Include(x => x.MedicamentoLote)
                .OrderBy(x => x.MedicamentoLote.NomeMed)
                .ToList();
        }

        public List<Venda> ListarVendas()
        {
            return _context.Vendas
                .AsNoTracking()
                .Include(x => x.VendaItens)
                .ThenInclude(x => x.LoteVendaItem)
                .ThenInclude(x => x.MedicamentoLote)
                .OrderByDescending(x => x.Id)
                .ToList();
        }

        private Venda BuscarVenda(int id)
        {
            return _context.Vendas
                .Include(x => x.VendaItens)
                .ThenInclude(x => x.LoteVendaItem)
                .FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Venda não encontrada.");
        }

        // SALVAR VENDA

        public void Salvar(
            int id,
            DateTime data,
            string documento,
            string pagamento,
            List<VendaItem> itens)
        {
            // Evita reutilizar registros rastreados anteriormente
            _context.ChangeTracker.Clear();

            using var transacao = _context.Database
                .BeginTransaction(IsolationLevel.Serializable);

            Venda? existente = id == 0
                ? null
                : BuscarVenda(id);

            var venda = new Venda
            {
                DataVenda = DateTime.SpecifyKind(
                    data.Date, DateTimeKind.Unspecified),

                Documento = documento,

                FormaPagamento = pagamento
            };

            foreach (var item in itens)
            {
                var lote = _context.Lotes
                    .Find(item.LoteVendaItem.Id)
                    ?? throw new Exception(
                        "Lote não encontrado.");

                venda.VendaItens.Add(new VendaItem
                {
                    LoteVendaItem = lote,

                    Quantidade = item.Quantidade,

                    PrecoUnitario = item.PrecoUnitario,

                    Desconto = 0
                });
            }

            venda.ValorTotal = venda.VendaItens.Sum(x =>
                x.Quantidade * x.PrecoUnitario);

            new VendaValidator().ValidateAndThrow(venda);

            if (venda.ValorTotal > 99999999.99m)
            {
                throw new Exception(
                    "Valor total superior ao limite permitido.");
            }

            AjustarEstoque(
                existente?.VendaItens ?? new List<VendaItem>(),
                venda.VendaItens);

            if (existente == null)
            {
                _repository.Create(venda);
            }
            else
            {
                existente.DataVenda = venda.DataVenda;
                existente.Documento = venda.Documento;
                existente.FormaPagamento = venda.FormaPagamento;
                existente.ValorTotal = venda.ValorTotal;

                _context.VendaItens.RemoveRange(
                    existente.VendaItens.ToList());

                existente.VendaItens.Clear();

                existente.VendaItens.AddRange(
                    venda.VendaItens);

                _context.SaveChanges();
            }

            transacao.Commit();
        }

        // EXCLUIR VENDA

        public void Excluir(int id)
        {
            // Evita reutilizar registros rastreados anteriormente
            _context.ChangeTracker.Clear();

            using var transacao = _context.Database
                .BeginTransaction(IsolationLevel.Serializable);

            var venda = BuscarVenda(id);

            AjustarEstoque(
                venda.VendaItens,
                new List<VendaItem>());

            _repository.Delete(id);

            transacao.Commit();
        }

        // AJUSTAR ESTOQUE

        private void AjustarEstoque(
            IEnumerable<VendaItem> anteriores,
            IEnumerable<VendaItem> novos)
        {
            var estoqueAnterior = anteriores
                .GroupBy(x => x.LoteVendaItem.Id)
                .ToDictionary(
                    x => x.Key,
                    x => x.Sum(i => (long)i.Quantidade));

            var estoqueNovo = novos
                .GroupBy(x => x.LoteVendaItem.Id)
                .ToDictionary(
                    x => x.Key,
                    x => x.Sum(i => (long)i.Quantidade));

            var ids = estoqueAnterior.Keys
                .Union(estoqueNovo.Keys);

            foreach (int id in ids)
            {
                var lote = _context.Lotes.Find(id)
                    ?? throw new Exception(
                        "Lote não encontrado.");

                long anterior =
                    estoqueAnterior.GetValueOrDefault(id);

                long novo =
                    estoqueNovo.GetValueOrDefault(id);

                long saldo =
                    lote.Quantidade + anterior - novo;

                if (saldo < 0)
                {
                    throw new Exception(
                        "Estoque insuficiente no lote "
                        + lote.NumeroLote);
                }

                if (saldo > int.MaxValue)
                {
                    throw new Exception(
                        "Quantidade acima do limite permitido.");
                }

                if (novo > anterior &&
                    lote.DataValidade.Date < DateTime.Today)
                {
                    throw new Exception(
                        "O lote " + lote.NumeroLote
                        + " está vencido.");
                }

                lote.Quantidade = (int)saldo;
            }
        }
    }
}