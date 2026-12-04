using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TestSICOSS.Models;

public partial class BddpruebaSicossContext : DbContext
{
    public BddpruebaSicossContext()
    {
    }

    public BddpruebaSicossContext(DbContextOptions<BddpruebaSicossContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SuperDigitoUsuario> SuperDigitoUsuarios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:defaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SuperDigitoUsuario>(entity =>
        {
            entity.Property(e => e.DatFecha).HasDefaultValueSql("(getdate())", "DF_SuperDigitoUsuario_datFecha");

            entity.HasOne(d => d.IntIdUsuarioNavigation).WithMany(p => p.SuperDigitoUsuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuperDigitoUsuario_Usuarios");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
