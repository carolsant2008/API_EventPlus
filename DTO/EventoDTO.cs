using System.ComponentModel.DataAnnotations;

namespace EventPlus.WebAPI.DTO;

public class EventoDTO
{
    [Required(ErrorMessage = "O Nome do Evento é obrigatorio")]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "O Descricao do Evento é obrigatorio")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "O DataEvento do Evento é obrigatorio")]
    public string? DataEvento { get; set; }
}
