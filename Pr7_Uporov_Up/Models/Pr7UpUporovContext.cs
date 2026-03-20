using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Pr7_Uporov_Up.Models;

public partial class Pr7UpUporovContext : DbContext
{
    public Pr7UpUporovContext()
    {
    }

    public Pr7UpUporovContext(DbContextOptions<Pr7UpUporovContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Drife> Drives { get; set; }

    public virtual DbSet<Model> Models { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Scooter> Scooters { get; set; }

    public virtual DbSet<StatusesDrive> StatusesDrives { get; set; }

    public virtual DbSet<StatusesPay> StatusesPays { get; set; }

    public virtual DbSet<StatusesScooter> StatusesScooters { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=pr7_up_uporov;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Drife>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_drives_id");

            entity.ToTable("drives");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateFinish).HasColumnName("date_finish");
            entity.Property(e => e.DateStart).HasColumnName("date_start");
            entity.Property(e => e.Length).HasColumnName("length");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.ScooterId).HasColumnName("scooter_id");
            entity.Property(e => e.StatusDriveId).HasColumnName("status_drive_id");
            entity.Property(e => e.StatusPayId).HasColumnName("status_pay_id");
            entity.Property(e => e.TimeCount).HasColumnName("time_count");
            entity.Property(e => e.TimeFinish).HasColumnName("time_finish");
            entity.Property(e => e.TimeStart).HasColumnName("time_start");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Scooter).WithMany(p => p.Drives)
                .HasForeignKey(d => d.ScooterId)
                .HasConstraintName("fk_drives_to_scooters");

            entity.HasOne(d => d.StatusDrive).WithMany(p => p.Drives)
                .HasForeignKey(d => d.StatusDriveId)
                .HasConstraintName("fk_drives_to_statuses_drive");

            entity.HasOne(d => d.StatusPay).WithMany(p => p.Drives)
                .HasForeignKey(d => d.StatusPayId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_drives_to_statuses_pay");

            entity.HasOne(d => d.User).WithMany(p => p.Drives)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_drives_to_users");
        });

        modelBuilder.Entity<Model>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_models_id");

            entity.ToTable("models");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Length).HasColumnName("length");
            entity.Property(e => e.ModelName).HasColumnName("model_name");
            entity.Property(e => e.Power).HasColumnName("power");
            entity.Property(e => e.PriceMinets)
                .HasColumnType("money")
                .HasColumnName("price_minets");
            entity.Property(e => e.Speed).HasColumnName("speed");
            entity.Property(e => e.Weight).HasColumnName("weight");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_roles_id");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<Scooter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_scooters_id");

            entity.ToTable("scooters");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Charge).HasColumnName("charge");
            entity.Property(e => e.DateBuy).HasColumnName("date_buy");
            entity.Property(e => e.Location).HasColumnName("location");
            entity.Property(e => e.Mileage).HasColumnName("mileage");
            entity.Property(e => e.ModelId).HasColumnName("model_id");
            entity.Property(e => e.SerialNum).HasColumnName("serial_num");
            entity.Property(e => e.StatusScooter).HasColumnName("status_scooter");

            entity.HasOne(d => d.Model).WithMany(p => p.Scooters)
                .HasForeignKey(d => d.ModelId)
                .HasConstraintName("fk_scooters_to_models");

            entity.HasOne(d => d.StatusScooterNavigation).WithMany(p => p.Scooters)
                .HasForeignKey(d => d.StatusScooter)
                .HasConstraintName("fk_scooters_to_statuses_scooter");
        });

        modelBuilder.Entity<StatusesDrive>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_statuses_drive_id");

            entity.ToTable("statuses_drive");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<StatusesPay>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_statuses_pay_id");

            entity.ToTable("statuses_pay");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<StatusesScooter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_statuses_scooter_id");

            entity.ToTable("statuses_scooter");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_users_id");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateRegist).HasColumnName("date_regist");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Pass).HasColumnName("pass");
            entity.Property(e => e.Telefone).HasColumnName("telefone");
            entity.Property(e => e.UserName).HasColumnName("user_name");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .HasConstraintName("fk_users_to_roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
