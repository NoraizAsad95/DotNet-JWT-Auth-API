using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI_JWT_Auth.Models;

public partial class User
{
    [Key]
    public int UserId { get; set; }

    [StringLength(50)]
    public string? Username { get; set; }

    public string PasswordHash { get; set; } = null!;

    [StringLength(20)]
    public string? Role { get; set; }
}
