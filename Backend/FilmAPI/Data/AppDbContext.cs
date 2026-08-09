using Microsoft.EntityFrameworkCore;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public virtual DbSet<Film> Films { get; set; } = null!;
    public virtual DbSet<FilmCast> FilmCasts { get; set; } = null!;
    public virtual DbSet<Person> Persons { get; set; } = null!;
    public virtual DbSet<Genre> Genres { get; set; } = null!;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Film>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.ReleaseDate).HasColumnType("date").IsRequired();

            entity.HasOne(g => g.Genre).WithMany(f => f.Films)
                .HasForeignKey(f => f.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<FilmCast>(entity =>
        {
            entity.HasKey(e => new { e.FilmID, e.PersonID });


            entity.HasOne(fc => fc.Film)
                .WithMany(f => f.FilmCasts)
                .HasForeignKey(fc => fc.FilmID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(fc => fc.Person)
                .WithMany(p => p.FilmCasts)
                .HasForeignKey(fc => fc.PersonID)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.FirstName).IsRequired();
            entity.Property(e => e.LastName).IsRequired();
            entity.Property(e => e.DateOfBirth).HasColumnType("date").IsRequired();
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired();
        });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

}