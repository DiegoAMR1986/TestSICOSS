using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TestSICOSS.Models;

[Table("SuperDigitoUsuario")]
public partial class SuperDigitoUsuario
{
    [Key]
    [Column("intIdSuperDigito")]
    public int IntIdSuperDigito { get; set; }

    [Column("intIdUsuario")]
    public int IntIdUsuario { get; set; }

    [Column("intNumero")]
    public int IntNumero { get; set; }

    [Column("intResultado")]
    public int IntResultado { get; set; }

    [Column("datFecha", TypeName = "datetime")]
    public DateTime DatFecha { get; set; }

    [Column("bitBaja")]
    public bool BitBaja { get; set; }

    [ForeignKey("IntIdUsuario")]
    [InverseProperty("SuperDigitoUsuarios")]
    public virtual Usuario IntIdUsuarioNavigation { get; set; } = null!;
}
