using System.ComponentModel.DataAnnotations;

namespace DateTime.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$", ErrorMessage = "O nome deve conter apenas letras e espaços")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "O telefone é obrigatório")]
    [StringLength(20, MinimumLength = 10, ErrorMessage = "O telefone deve ter 10 ou 11 números")]
    [RegularExpression(@"^\d{10,11}$", ErrorMessage = "O telefone deve conter apenas números (10 ou 11 dígitos)")]
    public string Telefone { get; set; } = "";

    [Required(ErrorMessage = "O e-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Informe um e-mail válido (ex: nome@dominio.com)")]
    public string Email { get; set; } = "";

    // Um cliente pode ter vários agendamentos
    public List<Agendamento> Agendamentos { get; set; } = new();
}
