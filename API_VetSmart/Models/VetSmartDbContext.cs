using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_VetSmart.Models;

public partial class VetSmartDbContext : DbContext
{
    public VetSmartDbContext()
    {
    }

    public VetSmartDbContext(DbContextOptions<VetSmartDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alergia> Alergias { get; set; }

    public virtual DbSet<Cita> Citas { get; set; }

    public virtual DbSet<HistorialMedico> HistorialMedicos { get; set; }

    public virtual DbSet<Mascota> Mascotas { get; set; }

    public virtual DbSet<MascotaAlergia> MascotaAlergias { get; set; }

    public virtual DbSet<MascotaVacuna> MascotaVacunas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vacuna> Vacunas { get; set; }

    public virtual DbSet<Veterinario> Veterinarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alergia>(entity =>
        {
            entity.HasKey(e => e.AlergiaId).HasName("PK__Alergias__815BBDA3B750FF06");

            entity.Property(e => e.AlergiaId).HasColumnName("AlergiaID");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Tipo).HasMaxLength(50);
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.HasKey(e => e.CitaId).HasName("PK__Citas__F0E2D9F2904BBEBB");

            entity.Property(e => e.CitaId).HasColumnName("CitaID");
            entity.Property(e => e.CitaDescripcion).HasMaxLength(500);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.MascotaId).HasColumnName("MascotaID");
            entity.Property(e => e.Motivo).HasMaxLength(500);
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");
            entity.Property(e => e.VeterinarioId).HasColumnName("VeterinarioID");

            entity.HasOne(d => d.Mascota).WithMany(p => p.Cita)
                .HasForeignKey(d => d.MascotaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Citas_Mascotas");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Cita)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Citas_Usuarios");

            entity.HasOne(d => d.Veterinario).WithMany(p => p.Cita)
                .HasForeignKey(d => d.VeterinarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Citas_Veterinarios");
        });

        modelBuilder.Entity<HistorialMedico>(entity =>
        {
            entity.HasKey(e => e.HistorialId).HasName("PK__Historia__975206EFBCA19B81");

            entity.ToTable("HistorialMedico");

            entity.Property(e => e.HistorialId).HasColumnName("HistorialID");
            entity.Property(e => e.FechaConsulta).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MascotaId).HasColumnName("MascotaID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");
            entity.Property(e => e.VeterinarioId).HasColumnName("VeterinarioID");

            entity.HasOne(d => d.Mascota).WithMany(p => p.HistorialMedicos)
                .HasForeignKey(d => d.MascotaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialMedico_Mascotas");

            entity.HasOne(d => d.Usuario).WithMany(p => p.HistorialMedicos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialMedico_Usuarios");

            entity.HasOne(d => d.Veterinario).WithMany(p => p.HistorialMedicos)
                .HasForeignKey(d => d.VeterinarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialMedico_Veterinarios");
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.HasKey(e => e.MascotaId).HasName("PK__Mascotas__8DBC411C0ACF4D4D");

            entity.Property(e => e.MascotaId).HasColumnName("MascotaID");
            entity.Property(e => e.Especie).HasMaxLength(50);
            entity.Property(e => e.FotoUrl).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Raza).HasMaxLength(50);
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Mascota)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Mascotas_Usuarios");
        });

        modelBuilder.Entity<MascotaAlergia>(entity =>
        {
            entity.HasKey(e => e.MascotaAlergiaId).HasName("PK__MascotaA__0819DFC203B7CE92");

            entity.Property(e => e.MascotaAlergiaId).HasColumnName("MascotaAlergiaID");
            entity.Property(e => e.AlergiaId).HasColumnName("AlergiaID");
            entity.Property(e => e.MascotaId).HasColumnName("MascotaID");
            entity.Property(e => e.Notas).HasMaxLength(500);

            entity.HasOne(d => d.Alergia).WithMany(p => p.MascotaAlergia)
                .HasForeignKey(d => d.AlergiaId)
                .HasConstraintName("FK_MascotaAlergias_Alergias");

            entity.HasOne(d => d.Mascota).WithMany(p => p.MascotaAlergia)
                .HasForeignKey(d => d.MascotaId)
                .HasConstraintName("FK_MascotaAlergias_Mascotas");
        });

        modelBuilder.Entity<MascotaVacuna>(entity =>
        {
            entity.HasKey(e => e.MascotaVacunaId).HasName("PK__MascotaV__84F6A3F4D6C7BD57");

            entity.Property(e => e.MascotaVacunaId).HasColumnName("MascotaVacunaID");
            entity.Property(e => e.Lote).HasMaxLength(50);
            entity.Property(e => e.MascotaId).HasColumnName("MascotaID");
            entity.Property(e => e.VacunaId).HasColumnName("VacunaID");

            entity.HasOne(d => d.Mascota).WithMany(p => p.MascotaVacunas)
                .HasForeignKey(d => d.MascotaId)
                .HasConstraintName("FK_MascotaVacunas_Mascotas");

            entity.HasOne(d => d.Vacuna).WithMany(p => p.MascotaVacunas)
                .HasForeignKey(d => d.VacunaId)
                .HasConstraintName("FK_MascotaVacunas_Vacunas");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuarios__2B3DE798078AB079");

            entity.HasIndex(e => e.Email, "UQ__Usuarios__A9D105340C43361C").IsUnique();

            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");
            entity.Property(e => e.Direccion).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NombreCompleto).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Vacuna>(entity =>
        {
            entity.HasKey(e => e.VacunaId).HasName("PK__Vacunas__DCE44CFFA69794AF");

            entity.Property(e => e.VacunaId).HasColumnName("VacunaID");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<Veterinario>(entity =>
        {
            entity.HasKey(e => e.VeterinarioId).HasName("PK__Veterina__61A751129953CE77");

            entity.HasIndex(e => e.Email, "UQ__Veterina__A9D1053488E8E72E").IsUnique();

            entity.Property(e => e.VeterinarioId).HasColumnName("VeterinarioID");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Especialidad).HasMaxLength(100);
            entity.Property(e => e.FotoUrl).HasMaxLength(500);
            entity.Property(e => e.NombreCompleto).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
