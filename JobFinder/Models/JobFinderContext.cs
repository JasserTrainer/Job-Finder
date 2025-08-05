using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace JobFinder.Models
{
    public partial class JobFinderContext : DbContext
    {
        public JobFinderContext()
        {
        }

        public JobFinderContext(DbContextOptions<JobFinderContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Company> Company { get; set; }
        public virtual DbSet<CompanyEmployee> CompanyEmployee { get; set; }
        public virtual DbSet<Customer> Customer { get; set; }
        public virtual DbSet<CustomerBadge> CustomerBadge { get; set; }
        public virtual DbSet<CustomerExam> CustomerExam { get; set; }
        public virtual DbSet<CustomerExperinces> CustomerExperinces { get; set; }
        public virtual DbSet<CustomerFollowCompany> CustomerFollowCompany { get; set; }
        public virtual DbSet<CustomerJobs> CustomerJobs { get; set; }
        public virtual DbSet<CustomerQuery> CustomerQuery { get; set; }
        public virtual DbSet<CustomerSkills> CustomerSkills { get; set; }
        public virtual DbSet<CustomerTakeService> CustomerTakeService { get; set; }
        public virtual DbSet<EmploymentAd> EmploymentAd { get; set; }
        public virtual DbSet<EmploymentAdSkills> EmploymentAdSkills { get; set; }
        public virtual DbSet<Exam> Exam { get; set; }
        public virtual DbSet<ExperinceType> ExperinceType { get; set; }
        public virtual DbSet<Feeds> Feeds { get; set; }
        public virtual DbSet<JobApplicationStatus> JobApplicationStatus { get; set; }
        public virtual DbSet<JobSkills> JobSkills { get; set; }
        public virtual DbSet<JobTitle> JobTitle { get; set; }
        public virtual DbSet<JobType> JobType { get; set; }
        public virtual DbSet<Level> Level { get; set; }
        public virtual DbSet<Login> Login { get; set; }
        public virtual DbSet<Options> Options { get; set; }
        public virtual DbSet<PayRange> PayRange { get; set; }
        public virtual DbSet<PaymentMethod> PaymentMethod { get; set; }
        public virtual DbSet<Post> Post { get; set; }
        public virtual DbSet<PostComment> PostComment { get; set; }
        public virtual DbSet<PostLike> PostLike { get; set; }
        public virtual DbSet<RoleType> RoleType { get; set; }
        public virtual DbSet<Service> Service { get; set; }
        public virtual DbSet<ServiceType> ServiceType { get; set; }
        public virtual DbSet<SkillsBadge> SkillsBadge { get; set; }
        public virtual DbSet<SkillsType> SkillsType { get; set; }
        public virtual DbSet<SocialMediaLinks> SocialMediaLinks { get; set; }
        public virtual DbSet<Status> Status { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=DESKTOP-D80NIJG\\SQLEXPRESS;Database=JobFinder;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(e => e.Description)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Company>(entity =>
            {
                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.AdminId).HasColumnName("AdminID");

                entity.Property(e => e.CreationDate).HasColumnType("datetime");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.LastUpdate).HasColumnType("datetime");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.Pio)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.PreviewVideoPath)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.ProfileImage)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.YearFounded)
                    .IsRequired()
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.HasOne(d => d.Admin)
                    .WithMany(p => p.Company)
                    .HasForeignKey(d => d.AdminId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Company_Customer");
            });

            modelBuilder.Entity<CompanyEmployee>(entity =>
            {
                entity.Property(e => e.CreationDate).HasColumnType("datetime");

                entity.Property(e => e.HiringDate).HasColumnType("datetime");

                entity.Property(e => e.LastUpdate).HasColumnType("datetime");

                entity.HasOne(d => d.Company)
                    .WithMany(p => p.CompanyEmployee)
                    .HasForeignKey(d => d.CompanyId)
                    .HasConstraintName("FK_CompanyEmployee_Company");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CompanyEmployee)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CompanyEmployee_Customer");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(180)
                    .IsUnicode(false);

                entity.Property(e => e.BirthDate).HasColumnType("date");

                entity.Property(e => e.CreateationDate).HasColumnType("datetime");

                entity.Property(e => e.CvFilePath)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.JobTitle)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("lastUpdate")
                    .HasColumnType("datetime");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(13)
                    .IsUnicode(false);

                entity.Property(e => e.Pio)
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.ProfileImagePath)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.StatusId).HasColumnName("statusId");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.Customer)
                    .HasForeignKey(d => d.StatusId)
                    .HasConstraintName("FK_Customer_Status");
            });

            modelBuilder.Entity<CustomerBadge>(entity =>
            {
                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerBadge)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerBadge_Customer");

                entity.HasOne(d => d.SkillsBadge)
                    .WithMany(p => p.CustomerBadge)
                    .HasForeignKey(d => d.SkillsBadgeId)
                    .HasConstraintName("FK_CustomerBadge_SkillsBadge");
            });

            modelBuilder.Entity<CustomerExam>(entity =>
            {
                entity.HasKey(e => e.CustomerExamsId);

                entity.Property(e => e.CustomerExamsId).ValueGeneratedOnAdd();

                entity.HasOne(d => d.CustomerExams)
                    .WithOne(p => p.CustomerExam)
                    .HasForeignKey<CustomerExam>(d => d.CustomerExamsId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CustomerExam_Exam");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerExam)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerExam_Customer");
            });

            modelBuilder.Entity<CustomerExperinces>(entity =>
            {
                entity.Property(e => e.City).IsUnicode(false);

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.Orgnaization).IsUnicode(false);

                entity.Property(e => e.Title).IsUnicode(false);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerExperinces)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerExperinces_Customer");

                entity.HasOne(d => d.ExperinceType)
                    .WithMany(p => p.CustomerExperinces)
                    .HasForeignKey(d => d.ExperinceTypeId)
                    .HasConstraintName("FK_CustomerExperinces_ExperinceType");
            });

            modelBuilder.Entity<CustomerFollowCompany>(entity =>
            {
                entity.HasKey(e => e.CustomerFollowCompanyd)
                    .HasName("PK_CustomerFollow");

                entity.HasOne(d => d.Company)
                    .WithMany(p => p.CustomerFollowCompany)
                    .HasForeignKey(d => d.CompanyId)
                    .HasConstraintName("FK_CustomerFollow_Company");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerFollowCompany)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerFollow_Customer");
            });

            modelBuilder.Entity<CustomerJobs>(entity =>
            {
                entity.Property(e => e.LastUpdate)
                    .HasColumnName("lastUpdate")
                    .HasColumnType("datetime");

                entity.Property(e => e.Notes).IsUnicode(false);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerJobs)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerJobs_Customer");

                entity.HasOne(d => d.Employment)
                    .WithMany(p => p.CustomerJobs)
                    .HasForeignKey(d => d.EmploymentId)
                    .HasConstraintName("FK_CustomerJobs_EmploymentAd");

                entity.HasOne(d => d.JobApplicationStatus)
                    .WithMany(p => p.CustomerJobs)
                    .HasForeignKey(d => d.JobApplicationStatusId)
                    .HasConstraintName("FK_CustomerJobs_JobApplicationStatus");
            });

            modelBuilder.Entity<CustomerQuery>(entity =>
            {
                entity.Property(e => e.CreationDate).HasColumnType("datetime");

                entity.Property(e => e.QueryText)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.Company)
                    .WithMany(p => p.CustomerQuery)
                    .HasForeignKey(d => d.CompanyId)
                    .HasConstraintName("FK_CustomerQuery_Company");

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerQuery)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerQuery_Customer");
            });

            modelBuilder.Entity<CustomerSkills>(entity =>
            {
                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerSkills)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerSkills_Customer");

                entity.HasOne(d => d.SkillsType)
                    .WithMany(p => p.CustomerSkills)
                    .HasForeignKey(d => d.SkillsTypeId)
                    .HasConstraintName("FK_CustomerSkills_SkillsType");
            });

            modelBuilder.Entity<CustomerTakeService>(entity =>
            {
                entity.HasKey(e => e.CustomerTakeSreviceId);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.CustomerTakeService)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_CustomerTakeService_Customer");

                entity.HasOne(d => d.Service)
                    .WithMany(p => p.CustomerTakeService)
                    .HasForeignKey(d => d.ServiceId)
                    .HasConstraintName("FK_CustomerTakeService_Service");
            });

            modelBuilder.Entity<EmploymentAd>(entity =>
            {
                entity.Property(e => e.CreationDate).HasColumnType("datetime");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.HasOne(d => d.Company)
                    .WithMany(p => p.EmploymentAd)
                    .HasForeignKey(d => d.CompanyId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmploymentAd_Company");

                entity.HasOne(d => d.Exam)
                    .WithMany(p => p.EmploymentAd)
                    .HasForeignKey(d => d.ExamId)
                    .HasConstraintName("FK_EmploymentAd_Exam");

                entity.HasOne(d => d.JobTitle)
                    .WithMany(p => p.EmploymentAd)
                    .HasForeignKey(d => d.JobTitleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmploymentAd_JobTitle");

                entity.HasOne(d => d.JobType)
                    .WithMany(p => p.EmploymentAd)
                    .HasForeignKey(d => d.JobTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmploymentAd_JobType");

                entity.HasOne(d => d.Level)
                    .WithMany(p => p.EmploymentAd)
                    .HasForeignKey(d => d.LevelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmploymentAd_Level");

                entity.HasOne(d => d.PayRange)
                    .WithMany(p => p.EmploymentAd)
                    .HasForeignKey(d => d.PayRangeId)
                    .HasConstraintName("FK_EmploymentAd_PayRange");
            });

            modelBuilder.Entity<EmploymentAdSkills>(entity =>
            {
                entity.Property(e => e.EmploymentAdSkillsId).HasColumnName("EmploymentAdSkillsID");

                entity.Property(e => e.EmploymentAdId).HasColumnName("EmploymentAdID");

                entity.Property(e => e.JobSkillsId).HasColumnName("JobSkillsID");

                entity.HasOne(d => d.EmploymentAd)
                    .WithMany(p => p.EmploymentAdSkills)
                    .HasForeignKey(d => d.EmploymentAdId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmploymentAdSkills_EmploymentAd");

                entity.HasOne(d => d.JobSkills)
                    .WithMany(p => p.EmploymentAdSkills)
                    .HasForeignKey(d => d.JobSkillsId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmploymentAdSkills_JobSkills");
            });

            modelBuilder.Entity<Exam>(entity =>
            {
                entity.Property(e => e.Notes)
                    .HasMaxLength(300)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ExperinceType>(entity =>
            {
                entity.Property(e => e.Type)
                    .HasMaxLength(60)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Feeds>(entity =>
            {
                entity.HasKey(e => e.FeedId);

                entity.Property(e => e.FeedId).HasColumnName("FeedID");

                entity.Property(e => e.CustomerId).HasColumnName("customerId");

                entity.Property(e => e.Text)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.Feeds)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_Feeds_Customer");
            });

            modelBuilder.Entity<JobApplicationStatus>(entity =>
            {
                entity.Property(e => e.Title).IsUnicode(false);
            });

            modelBuilder.Entity<JobSkills>(entity =>
            {
                entity.Property(e => e.SkillsTitle)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<JobTitle>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.JobTitle)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK_JobTitle_Category");
            });

            modelBuilder.Entity<JobType>(entity =>
            {
                entity.HasKey(e => e.JopTypeId);

                entity.Property(e => e.Description)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Level>(entity =>
            {
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Login>(entity =>
            {
                entity.Property(e => e.CreationDate).HasColumnType("datetime");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.LastUpdate)
                    .HasColumnName("lastUpdate")
                    .HasColumnType("datetime");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Login_Customer");

                entity.HasOne(d => d.RoleType)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.RoleTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Login_RoleType");
            });

            modelBuilder.Entity<Options>(entity =>
            {
                entity.Property(e => e.Answer1).IsUnicode(false);

                entity.Property(e => e.Answer2).IsUnicode(false);

                entity.Property(e => e.Answer3).IsUnicode(false);

                entity.Property(e => e.CorrectAnswer).IsUnicode(false);

                entity.Property(e => e.ImagePath).IsUnicode(false);

                entity.Property(e => e.Text).IsUnicode(false);

                entity.HasOne(d => d.Exam)
                    .WithMany(p => p.Options)
                    .HasForeignKey(d => d.ExamId)
                    .HasConstraintName("FK_Options_Exam");
            });

            modelBuilder.Entity<PaymentMethod>(entity =>
            {
                entity.Property(e => e.CardNumber)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Cvv)
                    .IsRequired()
                    .HasMaxLength(3)
                    .IsUnicode(false);

                entity.Property(e => e.ExpireDate)
                    .HasColumnName("expireDate")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<Post>(entity =>
            {
                entity.Property(e => e.Body).IsUnicode(false);

                entity.Property(e => e.CreationDate).HasColumnType("datetime");

                entity.Property(e => e.LastUpdate).HasColumnType("datetime");

                entity.Property(e => e.SharedFilePath)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.Property(e => e.SharedImagePath)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.Property(e => e.SharedVideoPath)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.Post)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_Post_Customer");
            });

            modelBuilder.Entity<PostComment>(entity =>
            {
                entity.Property(e => e.Comment)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.PostComment)
                    .HasForeignKey(d => d.CustomerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PostComment_Customer");

                entity.HasOne(d => d.Post)
                    .WithMany(p => p.PostComment)
                    .HasForeignKey(d => d.PostId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PostComment_Post");
            });

            modelBuilder.Entity<PostLike>(entity =>
            {
                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.PostLike)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_PostLike_Customer");

                entity.HasOne(d => d.Post)
                    .WithMany(p => p.PostLike)
                    .HasForeignKey(d => d.PostId)
                    .HasConstraintName("FK_PostLike_Post");
            });

            modelBuilder.Entity<RoleType>(entity =>
            {
                entity.Property(e => e.RoleName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(350)
                    .IsUnicode(false);

                entity.HasOne(d => d.PayRange)
                    .WithMany(p => p.Service)
                    .HasForeignKey(d => d.PayRangeId)
                    .HasConstraintName("FK_Service_PayRange");

                entity.HasOne(d => d.ServiceType)
                    .WithMany(p => p.Service)
                    .HasForeignKey(d => d.ServiceTypeId)
                    .HasConstraintName("FK_Service_ServiceType");
            });

            modelBuilder.Entity<ServiceType>(entity =>
            {
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<SkillsBadge>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<SkillsType>(entity =>
            {
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<SocialMediaLinks>(entity =>
            {
                entity.Property(e => e.FaceBookLink).IsUnicode(false);

                entity.Property(e => e.GitHubLink).IsUnicode(false);

                entity.Property(e => e.LinkdeInLink).IsUnicode(false);

                entity.Property(e => e.TwitterLink).IsUnicode(false);

                entity.Property(e => e.WhatsupLink).IsUnicode(false);

                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.SocialMediaLinks)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("FK_SocialMediaLinks_Customer");
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.Property(e => e.Name)
                    .HasMaxLength(350)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
