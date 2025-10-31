using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using Microsoft.AspNetCore.Identity;

namespace Api.DTOs;

public class PostPicDTO
{
    [Required]
    public Blob jens { get; set; }
    
    public IdentityUser User { get; set; }
}