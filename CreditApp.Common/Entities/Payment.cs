using CreditApp.Common.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CreditApp.Common.Entities;


public class Payment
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

    [Required]
    public PaymentStatusEnum Status { get; set; }

    [Required]
    public Guid TransactionId { get; set; }

    [Required]
    public Transaction Transaction { get; set; } = null!;

    [Required]
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
