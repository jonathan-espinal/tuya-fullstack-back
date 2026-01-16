using CreditApp.Common.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CreditApp.Common.Entities;


public class Transaction
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid CardId { get; set; }

    [Required]
    public Card Card { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }

    [Required]
    public TransactionTypeEnum Type { get; set; }

    public Guid? PaymentId { get; set; }
    public Payment? Payment { get; set; }

    [Required]
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
