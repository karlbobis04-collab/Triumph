using Microsoft.EntityFrameworkCore;

namespace Triumph.Models
{
    public partial class CompanyDBContext : DbContext
    {

        private readonly IConfiguration _configuration;
        public CompanyDBContext(DbContextOptions<CompanyDBContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        public virtual DbSet<Contact> Contacts { get; set; }

        public virtual DbSet<Language> Languages { get; set; }

        public virtual DbSet<Social> Socials { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<New> News { get; set; }
        public virtual DbSet<Career> Careers { get; set; }
        public virtual DbSet<Slider> Sliders { get; set; }
        public virtual DbSet<Scholarship> Scholarships { get; set; }
        public virtual DbSet<Subscribe> Subscribes { get; set; }
        public virtual DbSet<Webconfig> Webconfig { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("CompanyDB");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.ToTable("Contact");

                entity.Property(e => e.ContactId).HasColumnName("ContactID");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.Message).HasColumnType("text");

                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Subject).HasMaxLength(50);
                entity.Property(e => e.Phone).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });           
            modelBuilder.Entity<Scholarship>(entity =>
            {
                entity.ToTable("Scholarships");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.FirstName).HasMaxLength(50);
                entity.Property(e => e.LastName).HasMaxLength(50);
                entity.Property(e => e.SchoolCollegeUniversity).HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(50);
                entity.Property(e => e.ParentGuardian).HasMaxLength(50);
                entity.Property(e => e.ProgrammeDiscipline).HasMaxLength(50);
                entity.Property(e => e.Phone).HasMaxLength(50);
                entity.Property(e => e.Subject).HasMaxLength(50);
                entity.Property(e => e.EntranceDate).HasMaxLength(50);
                entity.Property(e => e.ExpectedGraduationDate).HasMaxLength(50);
                entity.Property(e => e.Age).HasMaxLength(50);
                entity.Property(e => e.Gender).HasMaxLength(50);
                entity.Property(e => e.Message).HasColumnType("text");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<Subscribe>(entity =>
            {
                entity.ToTable("Subscribes");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(50);               

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<Career>(entity =>
            {
                entity.ToTable("Careers");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.Email).HasMaxLength(50);
                entity.Property(e => e.DocumentUrl).HasMaxLength(50);
                entity.Property(e => e.Phone).HasMaxLength(50);
                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Message).HasColumnType("text");

            });

            modelBuilder.Entity<Language>(entity =>
            {
                entity.ToTable("Languages");
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.LangId).HasMaxLength(255);

                entity.Property(e => e.LangText).HasColumnType("text");


            });
            modelBuilder.Entity<Social>(entity =>
            {
                entity.ToTable("Socials");
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.SocialId).HasMaxLength(50);

                entity.Property(e => e.SocialUrl).HasMaxLength(255);


            });
             modelBuilder.Entity<New>(entity =>
             {
                 entity.ToTable("News");
                 entity.Property(e => e.Id).HasColumnName("Id");

                 entity.Property(e => e.Title).HasColumnType("text");
                 entity.Property(e => e.Text).HasColumnType("text");
                 entity.Property(e => e.PublishDate).HasMaxLength(50);
                 entity.Property(e => e.Hyperlink).HasColumnType("text");
                 entity.Property(e => e.ImageUrl).HasColumnType("text");
             });
            modelBuilder.Entity<Slider>(entity =>
            {
                entity.ToTable("Sliders");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Title).HasColumnType("text");
                entity.Property(e => e.Text).HasColumnType("text");
                entity.Property(e => e.ImageUrl).HasColumnType("text");
            });
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.Password).HasMaxLength(50);
                entity.Property(e => e.Role).HasMaxLength(50);

                entity.Property(e => e.Name).HasMaxLength(50);

                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });
            modelBuilder.Entity<Webconfig>(entity =>
            {
                entity.ToTable("Webconfig");
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.Item).HasMaxLength(50);

                entity.Property(e => e.Content).HasColumnType("text");


            });
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
