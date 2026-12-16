using System.ComponentModel.DataAnnotations;

namespace Kentico.Xperience.CRM.Sample.Models;

/// <summary>
/// Values a visitor submits through the sample contact form.
/// </summary>
public sealed class ContactFormModel
{
    // Salesforce accepts first names up to 40 characters and requires a last name of up to 80 characters.
    [MaxLength(40)]
    public string? FirstName { get; set; }


    [Required]
    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;


    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;


    public string? Message { get; set; }
}