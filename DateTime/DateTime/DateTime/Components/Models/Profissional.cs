using System.ComponentModel.DataAnnotations;

namespace DateTime.Models;

public class Profissional
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$", ErrorMessage = "O nome deve conter apenas letras e espaços")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "A especialidade é obrigatória")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "A especialidade deve ter entre 3 e 60 caracteres")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$", ErrorMessage = "A especialidade deve conter apenas letras e espaços")]
    public string Especialidade { get; set; } = "";

    // Um profissional pode ter vários agendamentos
    public List<Agendamento> Agendamentos { get; set; } = new();
}
