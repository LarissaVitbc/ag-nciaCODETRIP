using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenciaViagensApp.Models
{
    public enum StatusViagem
    {
        Agendada,
        Confirmada,
        EmAndamento,
        Concluida,
        Cancelada
    }

    public class Viagem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O destino é obrigatório")]
        [StringLength(100, ErrorMessage = "O destino deve ter no máximo 100 caracteres")]
        public string Destino { get; set; } = string.Empty;

        [Required(ErrorMessage = "A origem é obrigatória")]
        [StringLength(100, ErrorMessage = "A origem deve ter no máximo 100 caracteres")]
        public string Origem { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de partida é obrigatória")]
        [DataType(DataType.DateTime)]
        public DateTime DataPartida { get; set; }

        [Required(ErrorMessage = "A data de retorno é obrigatória")]
        [DataType(DataType.DateTime)]
        public DateTime DataRetorno { get; set; }

        [Range(1, 50, ErrorMessage = "O número de passageiros deve estar entre 1 e 50")]
        public int NumeroPassageiros { get; set; } = 1;

        [Range(0, double.MaxValue, ErrorMessage = "O preço total deve ser positivo")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecoTotal { get; set; }

        [StringLength(500, ErrorMessage = "As observações devem ter no máximo 500 caracteres")]
        public string? Observacoes { get; set; }

        public StatusViagem Status { get; set; } = StatusViagem.Agendada;

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        // Chaves estrangeiras
        [Required(ErrorMessage = "O cliente é obrigatório")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "O transporte é obrigatório")]
        public int TransporteId { get; set; }

        // Propriedades de navegação
        [ForeignKey("ClienteId")]
        public virtual Cliente Cliente { get; set; } = null!;

        [ForeignKey("TransporteId")]
        public virtual Transporte Transporte { get; set; } = null!;
    }
}

