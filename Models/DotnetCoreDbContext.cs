using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pomelo.EntityFrameworkCore;
using projectjv.Models;
namespace projectjv.Models
{
    public class DotnetCoreDbContext : DbContext
    {
        private readonly IConfiguration _config;
        public DotnetCoreDbContext(IConfiguration config) { _config = config; }
        public DotnetCoreDbContext(DbContextOptions<DotnetCoreDbContext> options, IConfiguration config) : base(options) { _config = config; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            var builder = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .AddEnvironmentVariables();

            IConfigurationRoot configuration = builder.Build();

            var value = configuration.GetConnectionString("DefaultConnection");
            //  optionsBuilder.UseMySql(connectionString: @"server=localhost;database=new_schema;uid=root;password=16102527;",
            optionsBuilder.UseMySql(value,
                  new MySqlServerVersion(new Version(10, 4, 17)));
        }
        public DbSet<category> category { get; set; }
        public DbSet<groupuser> groupuser { get; set; }
        public DbSet<teacher> teacher { get; set; }
        public DbSet<title> title { get; set; }
        public DbSet<student> student { get; set; }
        public DbSet<provinces> provinces { get; set; }
        public DbSet<districts> districts { get; set; }
        public DbSet<subdistricts> subdistricts { get; set; }
        public DbSet<systemsetting> systemsetting { get; set; }
        public DbSet<room> room { get; set; }
        public DbSet<level> level { get; set; }
        public DbSet<Account> account { get; set; }
        public DbSet<checkname> checkname { get; set; }
        public DbSet<tutorial> tutorial { get; set; }
        public DbSet<period> period { get; set; }
        public DbSet<behavior> behavior { get; set; }
        public DbSet<typebehavior> typebehavior { get; set; }
        public DbSet<behaviorDetail> behaviordetail { get; set; }
        public DbSet<visit> visit { get; set; }
        public DbSet<typevehicle> typevehicle { get; set; }
        public DbSet<vehicle> vehicle { get; set; }
        public DbSet<sdq> sdq { get; set; }
        public DbSet<Homeroom> homeroom { get; set; }
        public DbSet<behavioradd> behavioradd { get; set; }
        public DbSet<course> course { get; set; }
        public DbSet<Dcourse> dcourse { get; set; }
        public DbSet<periodDay> periodDay { get; set; }
        public DbSet<menumain> menumain { get; set; }
        public DbSet<menusub> menusub { get; set; }
        public DbSet<menumainregister> menumainregister { get; set; }
        public DbSet<menusubregister> menusubregister { get; set; }
        public DbSet<levelDb> levelDb { get; set; }
        public DbSet<menusubregisterGroup> menusubregisterGroup { get; set; }
        public DbSet<rfid> rfid { get; set; }
        public DbSet<approvevisit> approvevisit { get; set; }
        public DbSet<Hcouseregister> hcouseregister { get; set; }
        public DbSet<Dcouseregister> dcouseregister { get; set; }
        public DbSet<studentsfall> studentsfall { get; set; }
        public DbSet<Eq> eq { get; set; }
        public DbSet<approvesdqeq> approvesdqeq { get; set; }
        public DbSet<network> network { get; set; }
        public DbSet<networkgroup> networkgroup { get; set; }
        public DbSet<Parentschool> Parentschool { get; set; }
        public DbSet<LowAttendanceStudent> LowAttendanceStudent { get; set; }
        public DbSet<CharacterAssessment> characterAssessment { get; set; }
        public DbSet<StudentDeleteReason> studentdeletereasons { get; set; }
        public DbSet<projectssetting> projectssetting { get; set; }
        public DbSet<AnnualProject> annualproject { get; set; }
        public DbSet<MainActivity> mainactivity { get; set; }
        public DbSet<SubActivity> subactivity { get; set; }
        public DbSet<ActivityBudgetType> activitybudgettype { get; set; }
        public DbSet<ActivityResponsibility> activityresponsibility { get; set; }
        public DbSet<telegramsetting> telegramsetting { get; set; }
        //  public DbSet<TelegramSetting> TelegramSettings { get; set; }

        public DbSet<Group> groups { get; set; }
        public DbSet<StudentGroup> studentgroup { get; set; }
        public DbSet<Attendance> attendance { get; set; }
        public DbSet<AttendanceDetail> attendancedetail { get; set; }
        public DbSet<StudentGrades> studentgrades { get; set; }
        public DbSet<Holidays> holidays { get; set; }
        public DbSet<scantime> scantime { get; set; }


        ///buy
        ///
        public DbSet<HBuy> hbuy { get; set; }
        public DbSet<DBuy> dbuy { get; set; }

        public DbSet<AttributeEvaluation> AttributeEvaluation { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<ActivityBudgetType>()
    .Property(e => e.BudgetType)
    .HasConversion(
        v => v.ToString(),
        v => (BudgetType)Enum.Parse(typeof(BudgetType), v));
            builder.Entity<Dcouseregister>().HasKey(table => new
            {
                table.h_id,
                table.no
            });
            builder.Entity<Dcourse>().HasKey(table => new
            {
                table.hid,
                table.no
            });
            builder.Entity<StudentGroup>().HasKey(table => new
            {
                table.StudentGroupID,
                table.StudentID,
                table.GroupID
            });
            builder.Entity<StudentGrades>().HasKey(table => new
            {
                table.GroupID,
                table.GradeID,
                table.StudentID
            });
            builder.Entity<AttributeEvaluation>()
        .Property(ae => ae.StudentID)
        .HasColumnType("char(13)") // บังคับเป็น CHAR (Fixed Length)
        .IsRequired();
        builder.Entity<AttributeEvaluation>()
        .Property(ae => ae.StudentID)
        .UseCollation("utf8_general_ci");
        }

    }

}

