using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI_JWT_Auth.Models;

public partial class Author
{
    [Key]
    public int AuthorId { get; set; }

    [Column("Author_Name")]
    public string AuthorName { get; set; } = null!;

    [InverseProperty("Author")]
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
