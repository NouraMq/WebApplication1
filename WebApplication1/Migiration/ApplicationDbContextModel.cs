using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WebApplication1.Context;

namespace UserManagmentWebsite.Migiration
{
    [DbContext(typeof(ApplicationDbContext))]
    partial class ApplicationDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.22")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("todotask.Models.TaskCategory", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<DateTime>("CreatedAt")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("datetime2")
                    .HasDefaultValue(new DateTime(2025, 12, 16, 19, 40, 0, 432, DateTimeKind.Local).AddTicks(6689));

                b.Property<string>("Name")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.HasKey("Id");

                b.ToTable("taskCategories");
            });

            modelBuilder.Entity("todotask.Models.TodoTask", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<DateTime>("CreatedAt")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("datetime2")
                    .HasDefaultValue(new DateTime(2025, 12, 16, 19, 40, 0, 433, DateTimeKind.Local).AddTicks(425));

                b.Property<DateTime>("DeadLine")
                    .HasColumnType("datetime2");

                b.Property<string>("Description")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.Property<bool>("IsCompleted")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("bit")
                    .HasDefaultValue(false);

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("nvarchar(50)");

                b.Property<int>("TaskCategoryId")
                    .HasColumnType("int");

                b.HasKey("Id");

                b.HasIndex("TaskCategoryId");

                b.ToTable("todoTasks");
            });

            modelBuilder.Entity("todotask.Models.TodoTask", b =>
            {
                b.HasOne("todotask.Models.TaskCategory", "taskCategory")
                    .WithMany("todoTasks")
                    .HasForeignKey("TaskCategoryId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("taskCategory");
            });

            modelBuilder.Entity("todotask.Models.TaskCategory", b =>
            {
                b.Navigation("todoTasks");
            });
#pragma warning restore 612, 618
        }
    }
}