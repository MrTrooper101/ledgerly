using Ledgerly.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ledgerly.Api.Data.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.15")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity("Ledgerly.Api.Models.Category", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            entity.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("character varying(100)");
            entity.Property<Guid>("UserId").HasColumnType("uuid");
            entity.HasKey("Id");
            entity.HasIndex("UserId");
            entity.ToTable("Categories");
        });

        modelBuilder.Entity("Ledgerly.Api.Models.Expense", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            entity.Property<decimal>("Amount")
                .HasPrecision(12, 2)
                .HasColumnType("numeric(12,2)");
            entity.Property<Guid>("CategoryId").HasColumnType("uuid");
            entity.Property<string>("Description")
                .HasMaxLength(500)
                .HasColumnType("character varying(500)");
            entity.Property<DateOnly>("ExpenseDate").HasColumnType("date");
            entity.Property<Guid>("UserId").HasColumnType("uuid");
            entity.HasKey("Id");
            entity.HasIndex("CategoryId");
            entity.HasIndex("UserId", "ExpenseDate");
            entity.ToTable("Expenses");
        });

        modelBuilder.Entity("Ledgerly.Api.Models.User", entity =>
        {
            entity.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            entity.Property<string>("DisplayName")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("character varying(100)");
            entity.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(320)
                .HasColumnType("character varying(320)");
            entity.Property<string>("PasswordHash")
                .IsRequired()
                .HasColumnType("text");
            entity.HasKey("Id");
            entity.HasIndex("Email").IsUnique().HasDatabaseName("IX_Users_Email");
            entity.ToTable("Users");
        });

        modelBuilder.Entity("Ledgerly.Api.Models.Category", entity =>
        {
            entity.HasOne("Ledgerly.Api.Models.User", "User")
                .WithMany("Categories")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            entity.Navigation("User");
        });

        modelBuilder.Entity("Ledgerly.Api.Models.Expense", entity =>
        {
            entity.HasOne("Ledgerly.Api.Models.Category", "Category")
                .WithMany("Expenses")
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            entity.HasOne("Ledgerly.Api.Models.User", "User")
                .WithMany("Expenses")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            entity.Navigation("Category");
            entity.Navigation("User");
        });

        modelBuilder.Entity("Ledgerly.Api.Models.Category", entity =>
        {
            entity.Navigation("Expenses");
        });

        modelBuilder.Entity("Ledgerly.Api.Models.User", entity =>
        {
            entity.Navigation("Categories");
            entity.Navigation("Expenses");
        });
    }
}
