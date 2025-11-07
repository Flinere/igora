using System;
using System.Collections.Generic;
using AvaloniaApplication6.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApplication6.Context;

public partial class PostgresContext : DbContext
{
    public PostgresContext()
    {
    }

    public PostgresContext(DbContextOptions<PostgresContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Addre> Addres { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Mail> Mail { get; set; }

    public virtual DbSet<Main> Mains { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Service1> Services1 { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=Fliner");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Addre>(entity =>
        {
            entity.HasKey(e => e.AddresId).HasName("addres_pkey");

            entity.ToTable("addres", "new");

            entity.Property(e => e.AddresId).HasColumnName("addres_id");
            entity.Property(e => e.Addres)
                .HasMaxLength(255)
                .HasColumnName("addres");
            entity.Property(e => e.Index).HasColumnName("index");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("client_pkey");

            entity.ToTable("client", "new");

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.AddresId).HasColumnName("addres_id");
            entity.Property(e => e.Birthday).HasColumnName("birthday");
            entity.Property(e => e.MainId).HasColumnName("main_id");
            entity.Property(e => e.PasNum).HasColumnName("pas_num");
            entity.Property(e => e.PasSerial).HasColumnName("pas_serial");

            entity.HasOne(d => d.Addres).WithMany(p => p.Clients)
                .HasForeignKey(d => d.AddresId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("client_addres_id_fkey");

            entity.HasOne(d => d.Main).WithMany(p => p.Clients)
                .HasForeignKey(d => d.MainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("client_main_id_fkey");
        });

        modelBuilder.Entity<Mail>(entity =>
        {
            entity.HasKey(e => e.MailId).HasName("mail_pkey");

            entity.ToTable("mail", "new");

            entity.Property(e => e.MailId).HasColumnName("mail_id");
            entity.Property(e => e.Mail1)
                .HasMaxLength(255)
                .HasColumnName("mail");
        });

        modelBuilder.Entity<Main>(entity =>
        {
            entity.HasKey(e => e.MainId).HasName("main_pkey");

            entity.ToTable("main", "new");

            entity.Property(e => e.MainId).HasColumnName("main_id");
            entity.Property(e => e.MailId).HasColumnName("mail_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasColumnType("character varying")
                .HasColumnName("password");
            entity.Property(e => e.image)
                .HasMaxLength(255)
                .HasColumnName("image");
            entity.HasOne(d => d.Mail).WithMany(p => p.Mains)
                .HasForeignKey(d => d.MailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("main_mail_id_fkey");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("orders_pkey");

            entity.ToTable("orders", "new");

            entity.Property(e => e.OrderId)
                .HasColumnName("order_id")
                .UseIdentityByDefaultColumn(); 

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.DataCreate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("data_create");
            entity.Property(e => e.DateClose).HasColumnName("date_close");
            entity.Property(e => e.NumberOrder)
                .HasMaxLength(255)
                .HasColumnName("number_order");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.TimeRent)
                .HasColumnType("character varying")
                .HasColumnName("time_rent");

            entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("orders_client_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("orders_status_id_fkey");
        }); 


        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("role_pkey");

            entity.ToTable("role", "new");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Role1)
                .HasMaxLength(255)
                .HasColumnName("role");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("service_pkey");

            entity.ToTable("service", "new");

            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.Kod)
                .HasMaxLength(255)
                .HasColumnName("kod");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Price).HasColumnName("price");
        });

        modelBuilder.Entity<Service1>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.ServiceId }).HasName("services_pk");

            entity.ToTable("services", "new");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");

            entity.HasOne(d => d.Service).WithMany(p => p.Service1s)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("services_service_id_fkey");
            
            entity.HasOne(d => d.Order).WithMany(p => p.Service1s)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("services_order_id_fkey");

            
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("status_pkey");

            entity.ToTable("status", "new");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("user_pkey");

            entity.ToTable("user", "new");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.DateIn).HasColumnName("date_in");
            entity.Property(e => e.Login)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("login");
            entity.Property(e => e.MainId).HasColumnName("main_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Main).WithMany(p => p.Users)
                .HasForeignKey(d => d.MainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_main_id_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
