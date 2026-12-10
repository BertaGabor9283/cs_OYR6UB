using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace cs_OYR6UB.Models;

public partial class FutonaploContext : DbContext
{
    public FutonaploContext()
    {
    }

    public FutonaploContext(DbContextOptions<FutonaploContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cipo> Cipos { get; set; }

    public virtual DbSet<Edze> Edzes { get; set; }

    public virtual DbSet<Futo> Futos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source=C:\\ZH\\ZH_hozott_anyag\\db\\futonaplo.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cipo>(entity =>
        {
            entity.HasKey(e => e.CipoSk);

            entity.ToTable("Cipo");

            entity.Property(e => e.MaxKm).HasDefaultValue(700);

            entity.HasOne(d => d.FutoFkNavigation).WithMany(p => p.Cipos).HasForeignKey(d => d.FutoFk);
        });

        modelBuilder.Entity<Edze>(entity =>
        {
            entity.HasKey(e => e.EdzesSk);

            entity.HasOne(d => d.CipoFkNavigation).WithMany(p => p.Edzes).HasForeignKey(d => d.CipoFk);

            entity.HasOne(d => d.FutoFkNavigation).WithMany(p => p.Edzes).HasForeignKey(d => d.FutoFk);
        });

        modelBuilder.Entity<Futo>(entity =>
        {
            entity.HasKey(e => e.FutoSk);

            entity.ToTable("Futo");

            entity.HasIndex(e => e.Email, "IX_Futo_Email").IsUnique();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
