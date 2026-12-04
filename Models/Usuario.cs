using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TestSICOSS.Models;

public partial class Usuario
{
    [Key]
    [Column("intIdUsuario")]
    public int IntIdUsuario { get; set; }

    [Column("strUsuario")]
    [StringLength(50)]
    [Unicode(false)]
    public string StrUsuario { get; set; } = null!;

    [Column("strContrasenia")]
    [StringLength(250)]
    [Unicode(false)]
    public string StrContrasenia { get; set; } = null!;

    [Column("bitBaja")]
    public bool BitBaja { get; set; }

    [InverseProperty("IntIdUsuarioNavigation")]
    public virtual ICollection<SuperDigitoUsuario> SuperDigitoUsuarios { get; set; } = new List<SuperDigitoUsuario>();
}
