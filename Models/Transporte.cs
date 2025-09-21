using System.ComponentModel.DataAnnotations;

namespace AgenciaViagensApp.Models
{
    public enum TipoTransporte
    {
        Aviao,
        Onibus,
        Carro,
        Trem,
        Navio,
        Outro
    }

    public class Transporte
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tipo de transporte é obrigatório")]
        public TipoTransporte Tipo { get; set; }

        [StringLength(100, ErrorMessage = "A empresa deve ter no máximo 100 caracteres")]
        public string? Empresa { get; set; }

        [StringLength(50, ErrorMessage = "O modelo deve ter no máximo 50 caracteres")]
        public string? Modelo { get; set; }

        [Range(1, 1000, ErrorMessage = "A capacidade deve estar entre 1 e 1000")]
        public int Capacidade { get; set; }

        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string? Descricao { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O preço por quilômetro deve ser positivo")]
        public decimal PrecoPorKm { get; set; }

        public bool Ativo { get; set; } = true;

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        // Relacionamento com Viagens
        public virtual ICollection<Viagem> Viagens { get; set; } = new List<Viagem>();
    }
}

