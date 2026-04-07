using System;
using System.ComponentModel.DataAnnotations;

namespace academico.Models
{
    public enum StatusProjeto
    {
        [Display(Name = "Em desenvolvimento")]
        EmDesenvolvimento,
        
        [Display(Name = "Em condições de Defesa")]
        EmCondicoesDeDefesa,
        
        [Display(Name = "Completo sem Implantar")]
        CompletoSemImplantar,
        
        [Display(Name = "Implantado")]
        Implantado
    }

    public class Projeto
    {
        [Key]
        public int ProjetoId { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode ultrapassar 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A sigla é obrigatória.")]
        [RegularExpression(@"^\S+$", ErrorMessage = "A sigla não pode conter espaços.")]
        public string Sigla { get; set; } = string.Empty;

        [Required(ErrorMessage = "O ano é obrigatório.")]
        public int Ano { get; set; }

        [Required(ErrorMessage = "O status é obrigatório.")]
        public StatusProjeto Status { get; set; }
    }
}