using API_CINESENAI.Interfaces;

namespace API_CINESENAI.Services
{
    // "Cobrador de mentira" para desenvolver e testar sem dinheiro real.
    // Para trocar por um gateway real, crie outra classe que implemente IGatewayPagamento
    // e troque UMA linha no Program.cs.
    public class GatewaySimulado : IGatewayPagamento
    {
        public ResultadoGateway Cobrar(decimal valor, string metodo)
        {
            // Aprova sempre. Para testar o caminho de recusa, mude para: new(false)
            return new ResultadoGateway(true);
        }
    }
}
