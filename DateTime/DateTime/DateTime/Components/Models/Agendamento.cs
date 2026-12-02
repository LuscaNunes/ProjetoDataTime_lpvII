using System.ComponentModel.DataAnnotations;

namespace DateTime.Models;

public class Agendamento : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe a data e hora")]
    public System.DateTime DataHora { get; set; } = CriarDataInicial();

    [Required(ErrorMessage = "Informe o serviço")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O serviço deve ter entre 3 e 100 caracteres")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$", ErrorMessage = "O serviço deve conter apenas letras e espaços")]
    public string Servico { get; set; } = "";

    [Required(ErrorMessage = "Selecione o status")]
    [RegularExpression(@"^(Agendado|Em Andamento|Concluído|Cancelado)$", ErrorMessage = "Status inválido")]
    public string Status { get; set; } = "Agendado";

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente")]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um profissional")]
    public int ProfissionalId { get; set; }
    public Profissional? Profissional { get; set; }

    private static System.DateTime CriarDataInicial()
    {
        var agora = System.DateTime.Now;
        return new System.DateTime(agora.Year, agora.Month, agora.Day, agora.Hour, agora.Minute, 0);
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DataHora.Year < 2020 || DataHora.Year > 2100)
        {
            yield return new ValidationResult(
                "Informe uma data válida entre 2020 e 2100",
                new[] { nameof(DataHora) });
        }
    }
}
