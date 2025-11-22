using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ASP_coreApp.Models;

public partial class FirstDbContext : DbContext
{
    public FirstDbContext()
    {
    }

    public FirstDbContext(DbContextOptions<FirstDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EPaymethod> EPaymethods { get; set; }

    public virtual DbSet<EmployeeInfo> EmployeeInfos { get; set; }

    public virtual DbSet<InLogin> InLogins { get; set; }

    public virtual DbSet<TblLogin> TblLogins { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=LAPTOP-LPRR1S5N\\SQLEXPRESS;Database=FIRST_DB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EPaymethod>(entity =>
        {
            entity.HasKey(e => e.EId).HasName("PK__e_paymet__3EB4214259967D62");

            entity.ToTable("e_paymethod");

            entity.Property(e => e.EId)
                .ValueGeneratedNever()
                .HasColumnName("e_Id");
            entity.Property(e => e.EName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("e_Name");
            entity.Property(e => e.EPaymethod1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("e_Paymethod");
        });

        modelBuilder.Entity<EmployeeInfo>(entity =>
        {
            entity.HasKey(e => e.EId).HasName("PK__employee__3EB42142FB823727");

            entity.ToTable("employee_info");

            entity.HasIndex(e => e.EPhnum, "UQ__employee__57FA446940E2127D").IsUnique();

            entity.Property(e => e.EId)
                .ValueGeneratedNever()
                .HasColumnName("e_Id");
            entity.Property(e => e.EJobRole)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("e_JobRole");
            entity.Property(e => e.EName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("e_Name");
            entity.Property(e => e.EPhnum).HasColumnName("e_Phnum");
            entity.Property(e => e.ESalary).HasColumnName("e_Salary");
        });

        modelBuilder.Entity<InLogin>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("in_login");

            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Userid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("userid");
        });

        modelBuilder.Entity<TblLogin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tbl_logi__3213E83FE93B77AC");

            entity.ToTable("tbl_login");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Designation)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeName)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Employee_Name");
            entity.Property(e => e.Password)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
