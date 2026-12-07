using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using MRP_Schauer.Model;
using MRP_Schauer.Model.Enums;
using Npgsql.NameTranslation;

namespace MRP_Schauer.Data;

internal sealed class MrpDbContext : DbContext
{
    private static DbContextOptions<MrpDbContext> Options = BuildOptions();

    public MrpDbContext() : base(Options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Media> Media => Set<Media>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Token> Tokens => Set<Token>();
    public DbSet<RatingLike> RatingLikes => Set<RatingLike>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

    private static DbContextOptions<MrpDbContext> BuildOptions()
    {
        Env.TraversePath().Load();

        string connectionString =
            $"Host=localhost;" +
            $"Port={Environment.GetEnvironmentVariable("POSTGRES_PORT")};" +
            $"Database={Environment.GetEnvironmentVariable("POSTGRES_DB")};" +
            $"Username={Environment.GetEnvironmentVariable("POSTGRES_USER")};" +
            $"Password={Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")};" +
            $"Include Error Detail=true";

        NpgsqlNullNameTranslator translator = new NpgsqlNullNameTranslator();

        return new DbContextOptionsBuilder<MrpDbContext>()
            .UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MapEnum<Genre>("genre", nameTranslator: translator);
                npgsql.MapEnum<Platform>("platform", nameTranslator: translator);
            })
            .UseSnakeCaseNamingConvention()
            .Options;
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(u => u.UserId);
        });

        modelBuilder.Entity<Media>(entity =>
        {
            entity.ToTable("media");
            entity.HasKey(m => m.MediaId);
            entity.Property(m => m.CreatedAt)
                  .HasColumnType("timestamp")
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.UseTptMappingStrategy();
        });

        modelBuilder.Entity<Movie>().ToTable("movies");
        modelBuilder.Entity<TvShow>().ToTable("tv_shows");
        modelBuilder.Entity<Game>().ToTable("games");

        
        modelBuilder.Entity<Rating>(entity =>
        {
            entity.ToTable("ratings");
            entity.HasKey(r => r.RatingId);
            entity.Property(r => r.CreatedAt)
                  .HasColumnType("timestamp")
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
        
        modelBuilder.Entity<RatingLike>(entity =>
        {
            entity.ToTable("rating_likes");
            entity.HasKey(l => new { l.RatingId, l.UserId }); 
            entity.Property(l => l.CreatedAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
        
        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.ToTable("favorites");
            entity.HasKey(f => new { f.UserId, f.MediaId });   // composite key
            entity.Property(f => f.CreatedAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
        
        modelBuilder.Entity<Token>(entity =>
        {
            entity.ToTable("tokens");
            entity.HasKey(t => t.Value);
            entity.Property(t => t.Value).HasColumnName("token");   
            entity.Property(t => t.CreatedAt).HasColumnType("timestamp");
            entity.Property(t => t.ExpiresAt).HasColumnType("timestamp");
        });
    }
}