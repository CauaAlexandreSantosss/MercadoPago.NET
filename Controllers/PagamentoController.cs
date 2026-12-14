using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    [Route("api/pagamentos")]
    [ApiController]
    [Authorize] // precisa de token
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamentoService _pagamentoService;

        public PagamentoController(IPagamentoService pagamentoService)
        {
            _pagamentoService = pagamentoService;
        }

        // POST api/pagamentos
        [HttpPost]
        public IActionResult Pagar(PagamentoCadastroDTO dto)
        {
            // O AuthController grava o id do usuário na claim "id" do token
            string? idDoToken = User.FindFirst("id")?.Value;
            if (!Guid.TryParse(idDoToken, out Guid usuarioId))
                return Unauthorized(new { mensagem = "Token inválido." }); // 401

            ResultadoPagamento resultado = _pagamentoService.Pagar(usuarioId, dto);

            if (resultado.Sucesso)
                return StatusCode(resultado.StatusHttp, resultado.Pagamento); // 201

            // 400, 402, 403, 404 ou 409, sempre no formato { mensagem } que o front exibe
            return StatusCode(resultado.StatusHttp, new { mensagem = resultado.Erro });
        }
    }
}
