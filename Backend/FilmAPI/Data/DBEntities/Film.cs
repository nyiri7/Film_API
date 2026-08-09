public partial class Film
{
    public int Id { get; set; }
    public int FilmLinkID { get; set; }

    public string Title { get; set; }

    public string? Description { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public int? GenreId { get; set; }

    public virtual Genre? Genre { get; set; }

    public virtual ICollection<FilmCast> FilmCasts { get; set; } = new List<FilmCast>();
}