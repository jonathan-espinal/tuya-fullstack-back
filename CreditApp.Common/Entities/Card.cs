using CreditApp.Common.Enums;
using System.ComponentModel.DataAnnotations;


namespace CreditApp.Common.Entities;


public class Card
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(16)]
    public string CardNumber { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string HolderName { get; set; } = null!;

    [Required]
    public DateTime ExpirationDate { get; set; }

    [Required]
    public CardBrandEnum Brand { get; set; }

    [Required]
    public CardTypeEnum Type { get; set; }

    [Required]
    public decimal CreditLimit { get; set; }

    [Required]
    public decimal CurrentBalance { get; set; }

    [Required]
    public bool Deleted { get; set; } = false;

    [Required]
    public bool Blocked { get; set; } = false;

    [Required]
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;


    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
