using System;
using System.Collections.Generic;
using Blazor.Models;
using Microsoft.EntityFrameworkCore;

namespace Blazor.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        
    }

    public virtual DbSet<Convocatoria> Convocatorias { get; set; }

    public virtual DbSet<EntidadLocal> EntidadLocals { get; set; }

    public virtual DbSet<Revision> Revisions { get; set; }

    public virtual DbSet<Subvencion> Subvenciones { get; set; }

    public virtual DbSet<Tecnico> Tecnicos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Convocatoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("convocatoria_pkey");

            entity.ToTable("convocatoria", "subvenciones");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Anyo)
                .HasPrecision(4)
                .HasColumnName("anyo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<EntidadLocal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("entidad_local_pkey");

            entity.ToTable("entidad_local", "subvenciones");

            entity.HasIndex(e => e.Cif, "entidad_local_cif_key").IsUnique();

            entity.HasIndex(e => e.CodigoIne, "entidad_local_codigo_ine_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cif)
                .HasMaxLength(9)
                .HasColumnName("cif");
            entity.Property(e => e.CodigoIne)
                .HasMaxLength(6)
                .HasColumnName("codigo_ine");
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Revision>(entity =>
        {
            entity.HasKey(e => new { e.IdTecnico, e.IdSubvencion }).HasName("pk_revision");

            entity.ToTable("revision", "subvenciones");

            entity.HasIndex(e => e.IdTecnico, "idx_revision_tecnico");

            entity.Property(e => e.IdTecnico).HasColumnName("id_tecnico");
            entity.Property(e => e.IdSubvencion).HasColumnName("id_subvencion");
            entity.Property(e => e.FechaAsignacion).HasColumnName("fecha_asignacion");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");

            entity.HasOne(d => d.IdSubvencionNavigation).WithMany(p => p.Revisions)
                .HasPrincipalKey(p => p.Idsubvencion)
                .HasForeignKey(d => d.IdSubvencion)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_revision_subvencion");

            entity.HasOne(d => d.IdTecnicoNavigation).WithMany(p => p.Revisions)
                .HasForeignKey(d => d.IdTecnico)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_revision_tecnico");
        });

        modelBuilder.Entity<Subvencion>(entity =>
        {
            entity.HasKey(e => new { e.Idsubvencion, e.IdEntidad, e.IdConvocatoria }).HasName("pk_subvencion");

            entity.ToTable("subvencion", "subvenciones");

            entity.HasIndex(e => e.IdConvocatoria, "idx_subvencion_convocatoria");

            entity.HasIndex(e => e.IdEntidad, "idx_subvencion_entidad");

            entity.HasIndex(e => e.Idsubvencion, "subvencion_idsubvencion_key").IsUnique();

            entity.Property(e => e.Idsubvencion)
                .ValueGeneratedOnAdd()
                .HasColumnName("idsubvencion");
            entity.Property(e => e.IdEntidad).HasColumnName("id_entidad");
            entity.Property(e => e.IdConvocatoria).HasColumnName("id_convocatoria");
            entity.Property(e => e.Estado)
                .HasMaxLength(10)
                .HasDefaultValueSql("'Solicitada'::character varying")
                .HasColumnName("estado");
            entity.Property(e => e.ImporteSolicitado)
                .HasPrecision(10, 2)
                .HasColumnName("importe_solicitado");
            entity.Property(e => e.NumeroExpediente)
                .HasMaxLength(9)
                .HasColumnName("numero_expediente");

            entity.HasOne(d => d.IdConvocatoriaNavigation).WithMany(p => p.Subvenciones)
                .HasForeignKey(d => d.IdConvocatoria)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_subvencion_convocatoria");

            entity.HasOne(d => d.IdEntidadNavigation).WithMany(p => p.Subvenciones)
                .HasForeignKey(d => d.IdEntidad)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_subvencion_entidad");
        });

        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tecnico_pkey");

            entity.ToTable("tecnico", "subvenciones");

            entity.HasIndex(e => e.Email, "tecnico_email_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
