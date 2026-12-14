using API_CINESENAI.Models;

namespace API_CINESENAI.Interfaces
{
    public interface IPagamentoRepository
    {
        // Reserva com Sessao (preço) e Assento (quantidade) carregados, pronta para cobrar
        Reservas? BuscarReservaParaPagamento(Guid reservaId);

        // Grava o pagamento e, se aprovado, ativa a reserva. Retorna false se já existir pagamento aprovado.
        bool Registrar(Pagamentos pagamento, Reservas reserva);
    }
}
