using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Repositories
{
    public class PagamentoRepository : IPagamentoRepository
    {
        private readonly CineSenaiContext _context;

        public PagamentoRepository(CineSenaiContext context)
        {
            _context = context;
        }

        public Reservas? BuscarReservaParaPagamento(Guid reservaId)
        {
            return _context.Reservas
                .Include(r => r.Sessao)   // para o preço
                .Include(r => r.Assento)  // para a quantidade de assentos
                .FirstOrDefault(r => r.Id == reservaId);
        }

        public bool Registrar(Pagamentos pagamento, Reservas reserva)
        {
            pagamento.Id = Guid.NewGuid();
            pagamento.CriadoEm = DateTime.UtcNow;

            _context.Pagamentos.Add(pagamento);

            // A reserva já está "rastreada" pelo contexto (veio do mesmo _context),
            // então mudar o Status aqui é gravado no mesmo SaveChanges.
            if (pagamento.Status == "APROVADO")
                reserva.Status = "ATIVA";

            try
            {
                // Um único SaveChanges = uma transação: grava pagamento + reserva, ou nenhum dos dois.
                _context.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                // 2601/2627 = violação do índice único UQ_pagamentos_reserva_aprovado (já foi paga)
                return false;
            }
        }
    }
}
