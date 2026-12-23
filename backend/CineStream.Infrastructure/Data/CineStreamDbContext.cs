using CineStream.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineStream.Infrastructure.Data;

public class CineStreamDbContext : DbContext
{
    public CineStreamDbContext(DbContextOptions<CineStreamDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<MovieGenre> MovieGenres => Set<MovieGenre>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<MovieFollow> MovieFollows => Set<MovieFollow>();
    public DbSet<WatchHistory> WatchHistories => Set<WatchHistory>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Showtime> Showtimes => Set<Showtime>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingSeat> BookingSeats => Set<BookingSeat>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<UserSubscription> UserSubscriptions => Set<UserSubscription>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Cấu hình toàn bộ bảng, khóa, chỉ mục, quan hệ và dữ liệu khởi tạo.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureAuthEntities(modelBuilder);
        ConfigureCatalogEntities(modelBuilder);
        ConfigureCinemaEntities(modelBuilder);
        ConfigureBillingEntities(modelBuilder);
        SeedInitialRoles(modelBuilder);
    }

    // Cấu hình các bảng thuộc phân hệ tài khoản, phân quyền và thông báo.
    private static void ConfigureAuthEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("ROLES");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(50);
            e.Property(x => x.Description).HasMaxLength(255);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("USERS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).IsRequired().HasMaxLength(256);
            e.Property(x => x.PasswordHash).HasMaxLength(512);
            e.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            e.Property(x => x.AvatarUrl).HasMaxLength(500);
            e.Property(x => x.GoogleId).HasMaxLength(128);
            e.HasIndex(x => x.Email).IsUnique();

            e.HasOne(x => x.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("REFRESH_TOKENS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Token).IsRequired().HasMaxLength(512);
            e.HasIndex(x => x.Token).IsUnique();

            e.HasOne(x => x.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Notification>(e =>
        {
            e.ToTable("NOTIFICATIONS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
            e.Property(x => x.Message).IsRequired().HasMaxLength(1000);
            e.Property(x => x.Type).IsRequired().IsUnicode(false).HasMaxLength(50);

            e.HasOne(x => x.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    // Cấu hình các bảng thuộc phân hệ kho phim, tập phim và tương tác người dùng.
    private static void ConfigureCatalogEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>(e =>
        {
            e.ToTable("GENRES");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.Slug).IsRequired().IsUnicode(false).HasMaxLength(120);
            e.HasIndex(x => x.Slug).IsUnique();
        });

        modelBuilder.Entity<Movie>(e =>
        {
            e.ToTable("MOVIES");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(250);
            e.Property(x => x.Slug).IsRequired().IsUnicode(false).HasMaxLength(260);
            e.Property(x => x.PosterUrl).HasMaxLength(500);
            e.Property(x => x.BackdropUrl).HasMaxLength(500);
            e.Property(x => x.TrailerUrl).HasMaxLength(500);
            e.Property(x => x.MovieType).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.Property(x => x.AccessLevel).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.Property(x => x.ApprovalStatus).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.Property(x => x.AverageRating).HasPrecision(3, 2);
            e.HasIndex(x => x.Slug).IsUnique();

            e.HasOne(x => x.CreatedByUser)
                .WithMany(u => u.CreatedMovies)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovieGenre>(e =>
        {
            e.ToTable("MOVIE_GENRES");
            e.HasKey(x => new { x.MovieId, x.GenreId });

            e.HasOne(x => x.Movie)
                .WithMany(m => m.MovieGenres)
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Genre)
                .WithMany(g => g.MovieGenres)
                .HasForeignKey(x => x.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Season>(e =>
        {
            e.ToTable("SEASONS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);

            e.HasOne(x => x.Movie)
                .WithMany(m => m.Seasons)
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Episode>(e =>
        {
            e.ToTable("EPISODES");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(250);
            e.Property(x => x.VideoSourceType).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.Property(x => x.VideoUrl).IsRequired().HasMaxLength(1000);
            e.Property(x => x.Status).IsRequired().IsUnicode(false).HasMaxLength(30);

            e.HasOne(x => x.Movie)
                .WithMany(m => m.Episodes)
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Season)
                .WithMany(s => s.Episodes)
                .HasForeignKey(x => x.SeasonId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Watchlist>(e =>
        {
            e.ToTable("WATCHLISTS");
            e.HasKey(x => new { x.UserId, x.MovieId });

            e.HasOne(x => x.User)
                .WithMany(u => u.Watchlists)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Movie)
                .WithMany(m => m.Watchlists)
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovieFollow>(e =>
        {
            e.ToTable("MOVIE_FOLLOWS");
            e.HasKey(x => new { x.UserId, x.MovieId });

            e.HasOne(x => x.User)
                .WithMany(u => u.MovieFollows)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Movie)
                .WithMany(m => m.MovieFollows)
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WatchHistory>(e =>
        {
            e.ToTable("WATCH_HISTORIES");
            e.HasKey(x => x.Id);

            e.HasOne(x => x.User)
                .WithMany(u => u.WatchHistories)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Episode)
                .WithMany(ep => ep.WatchHistories)
                .HasForeignKey(x => x.EpisodeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Review>(e =>
        {
            e.ToTable("REVIEWS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Content).IsRequired().HasMaxLength(2000);
            e.Property(x => x.Status).IsRequired().IsUnicode(false).HasMaxLength(30);

            e.HasOne(x => x.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Parent)
                .WithMany(r => r.Replies)
                .HasForeignKey(x => x.ParentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // Cấu hình các bảng thuộc phân hệ rạp chiếu, phòng, ghế, suất chiếu và đặt vé.
    private static void ConfigureCinemaEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cinema>(e =>
        {
            e.ToTable("CINEMAS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(150);
            e.Property(x => x.Address).IsRequired().HasMaxLength(300);
            e.Property(x => x.City).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Room>(e =>
        {
            e.ToTable("ROOMS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);

            e.HasOne(x => x.Cinema)
                .WithMany(c => c.Rooms)
                .HasForeignKey(x => x.CinemaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Seat>(e =>
        {
            e.ToTable("SEATS");
            e.HasKey(x => x.Id);
            e.Property(x => x.RowLabel).IsRequired().IsUnicode(false).HasMaxLength(5);
            e.Property(x => x.SeatType).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.HasIndex(x => new { x.RoomId, x.RowLabel, x.SeatNumber }).IsUnique();

            e.HasOne(x => x.Room)
                .WithMany(r => r.Seats)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Showtime>(e =>
        {
            e.ToTable("SHOWTIMES");
            e.HasKey(x => x.Id);
            e.Property(x => x.BasePrice).HasPrecision(18, 2);
            e.Property(x => x.Status).IsRequired().IsUnicode(false).HasMaxLength(30);

            e.HasOne(x => x.Movie)
                .WithMany(m => m.Showtimes)
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Room)
                .WithMany(r => r.Showtimes)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.ToTable("BOOKINGS");
            e.HasKey(x => x.Id);
            e.Property(x => x.BookingCode).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.Status).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.HasIndex(x => x.BookingCode).IsUnique();

            e.HasOne(x => x.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Showtime)
                .WithMany(s => s.Bookings)
                .HasForeignKey(x => x.ShowtimeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookingSeat>(e =>
        {
            e.ToTable("BOOKING_SEATS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Property(x => x.SeatHoldStatus).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.HasIndex(x => new { x.ShowtimeId, x.SeatId })
                .IsUnique()
                .HasFilter("[SeatHoldStatus] <> 'Released'");

            e.HasOne(x => x.Booking)
                .WithMany(b => b.BookingSeats)
                .HasForeignKey(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Showtime)
                .WithMany(s => s.BookingSeats)
                .HasForeignKey(x => x.ShowtimeId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Seat)
                .WithMany(st => st.BookingSeats)
                .HasForeignKey(x => x.SeatId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // Cấu hình các bảng thanh toán, gói hội viên và nhật ký hệ thống.
    private static void ConfigureBillingEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SubscriptionPlan>(e =>
        {
            e.ToTable("SUBSCRIPTION_PLANS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<UserSubscription>(e =>
        {
            e.ToTable("USER_SUBSCRIPTIONS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Status).IsRequired().IsUnicode(false).HasMaxLength(30);

            e.HasOne(x => x.User)
                .WithMany(u => u.UserSubscriptions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Plan)
                .WithMany(p => p.UserSubscriptions)
                .HasForeignKey(x => x.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.ToTable("PAYMENTS");
            e.HasKey(x => x.Id);
            e.Property(x => x.TargetType).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.Provider).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.Property(x => x.IdempotencyKey).IsRequired().IsUnicode(false).HasMaxLength(100);
            e.Property(x => x.ProviderTxnRef).HasMaxLength(150);
            e.Property(x => x.Status).IsRequired().IsUnicode(false).HasMaxLength(30);
            e.HasIndex(x => x.IdempotencyKey).IsUnique();

            e.HasOne(x => x.User)
                .WithMany(u => u.Payments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(x => x.BookingId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.UserSubscription)
                .WithMany(us => us.Payments)
                .HasForeignKey(x => x.UserSubscriptionId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("AUDIT_LOGS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Action).IsRequired().IsUnicode(false).HasMaxLength(50);
            e.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
            e.Property(x => x.EntityId).HasMaxLength(100);

            e.HasOne(x => x.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(x => x.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    // Khởi tạo sẵn 3 vai trò mặc định của hệ thống CineStream.
    private static void SeedInitialRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin", Description = "Quản trị hệ thống" },
            new Role { Id = 2, Name = "Uploader", Description = "Người đăng tải nội dung" },
            new Role { Id = 3, Name = "User", Description = "Người dùng phổ thông" }
        );
    }
}
