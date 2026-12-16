using System.ComponentModel.DataAnnotations;

namespace Kentico.Xperience.CRM.Sample.Models;

/// <summary>
/// Values a visitor submits through the sample contact form.
/// </summary>
public sealed class ContactFormModel
{
    [MaxLength(200)]
    public string? FirstName { get; set; }


    [MaxLength(200)]
    public string? LastName { get; set; }


    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;


    public string? Message { get; set; }
}