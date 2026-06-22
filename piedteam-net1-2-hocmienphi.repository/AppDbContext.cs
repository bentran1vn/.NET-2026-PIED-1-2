using Microsoft.EntityFrameworkCore;
using piedteam_net1_2_hocmienphi.repository.entity;

namespace piedteam_net1_2_hocmienphi.repository
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Mentor> Mentors { get; set; }
        public DbSet<MentorCategory> MentorCategories { get; set; }
        public DbSet<ApplyRequest> ApplyRequests { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<MentorFreeTime> MentorFreeTimes { get; set; }
        public DbSet<ApplyRequestCategory> ApplyRequestCategories { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(builder =>
            {
                builder
                    .Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(255);
                
                // Kĩ thuật Indexing
                builder
                    .HasIndex(u => u.Email)
                    .IsUnique();
                
                builder.Property(u => u.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                builder.Property(u => u.LastName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                builder
                    .HasOne(u => u.Mentor)
                    .WithOne(m => m.User)
                    .HasForeignKey<Mentor>(m => m.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(u => u.ApplyRequests)
                    .WithOne(m => m.User)
                    .HasForeignKey(m => m.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(u => u.Bookings)
                    .WithOne(m => m.User)
                    .HasForeignKey(m => m.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                /*
                 * // Khi mà mình chỉ định việc khai báo các mối quan hệ ở đây,
                       // các mối quan hệ sẽ không bao giờ bị tạo thiếu.
                       
                   // Mình có thể config các behavior (hành động)
                       // khi có sự thay đổi dữ liệu giữa các mối quan hệ
                       
                   // Ví dụ: 1 User thì có nhiều Meetings, vậy thì khi User đó bị xoá đi
                       // Thì các Meetings sẽ xử lí như thế nào - nó sống chết ra sao
                       // OnDelete -> sẽ làm sáng tỏ
                       
                   // DeleteBehavior.Cascade: Khi một User bị xóa, thì Meetings liên quan cũng sẽ bị xóa theo.
                   // DeleteBehavior.Restrict: Ngăn chặn việc xóa một User nếu có Meetings liên quan tồn tại.
                       //(Tham chiếu tới PK tồn tại)
                       // 1 Meeting còn thuộc về 1 User thì không xoá được
                   // DeleteBehavior.NoAction: Không thực hiện hành động gì đặc biệt khi User bị xóa. ( Gàn giống Restrict, xử lí ở DB)
                   // DeleteBehavior.SetNull: Khi một User bị xóa, thì trường UserId trong bảng Meeting sẽ được đặt thành NULL.
                   //(Áp dụng khi trường FK cho phép NULL)
                   
                   // Seed Data
                 */

                List<User> list = new List<User>()
                {
                };

                for (int i = 0; i <= 1000; i++)
                {
                    var newUser = new User()
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "FirstName" + i,
                        LastName = "LastName" + i,
                        Email = "email" + i + "@gmail.com",
                        Password = "123123",
                        Phone = "123123",
                        Role = "Student",
                        Age = "10",
                        IsDeleted = false
                    };
                    
                    list.Add(newUser);
                }
                
                builder.HasData(list);
            });
            
            modelBuilder.Entity<Mentor>(builder =>
            {
                builder
                    .HasMany(u => u.MentorCategories)
                    .WithOne(m => m.Mentor)
                    .HasForeignKey(m => m.MentorId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(u => u.Bookings)
                    .WithOne(m => m.Mentor)
                    .HasForeignKey(m => m.MentorId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(u => u.MentorFreeTimes)
                    .WithOne(m => m.Mentor)
                    .HasForeignKey(m => m.MentorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<Category>(builder =>
            {
                builder
                    .HasMany(u => u.MentorCategories)
                    .WithOne(m => m.Category)
                    .HasForeignKey(m => m.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                builder
                    .HasMany(u => u.ApplyRequestCategories)
                    .WithOne(m => m.Category)
                    .HasForeignKey(m => m.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<ApplyRequest>(builder =>
            {
                builder
                    .HasMany(u => u.ApplyRequestCategories)
                    .WithOne(m => m.ApplyRequest)
                    .HasForeignKey(m => m.ApplyRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

// TechLead kêu: Eh ku tạo mới table đi
// Em hiểu ngay mô hình 3 lớp (Trong file program): Đi vào Repo
// Em tìm ngay Folder Entity: Tạo mới Class Category
// Em khai báo các field: Id, Name.
// Em khai báo các field liên quan tới mối quan hệ: ParentId, Parent, Children
// Em đi vào DbContext khai báo
// Em chạy Migration để tạo ra file migration (Các phiên bản của DB)
// Em Update database