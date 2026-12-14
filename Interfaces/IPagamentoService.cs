using API_CINESENAI.DTO;

namespace API_CINESENAI.Interfaces
{
    // O service devolve isto; o controller só traduz para HTTP.
    public record ResultadoPagamento(bool Sucesso, int StatusHttp, string? Erro, PagamentoRespostaDTO? Pagamento);

    public interface IPagamentoService
    {
        ResultadoPagamento Pagar(Guid usuarioId, PagamentoCadastroDTO dto);
    }
}
