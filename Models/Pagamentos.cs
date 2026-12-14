namespace API_CINESENAI.Models;

// MODEL = cópia da tabela "pagamentos". Não é usado como JSON de API (para isso existe o DTO).
public partial class Pagamentos
{
    public Guid Id { get; set; }

    public Guid ReservaId { get; set; }

    public decimal Valor { get; set; }

    public string Metodo { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CriadoEm { get; set; }

    public virtual Reservas Reserva { get; set; } = null!;
}
