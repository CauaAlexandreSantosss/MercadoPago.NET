namespace API_CINESENAI.Interfaces
{
    // Resultado da cobrança, na NOSSA linguagem (não na de nenhum fornecedor).
    public record ResultadoGateway(bool Aprovado);

    // Contrato do "cobrador". Hoje: GatewaySimulado. Amanhã: Mercado Pago, Stripe...
    public interface IGatewayPagamento
    {
        ResultadoGateway Cobrar(decimal valor, string metodo);
    }
}
