public partial class FilmCast
{
    public int FilmID { get; set; }

    public int PersonID { get; set; }

    public string? CharacterName { get; set; }

    public virtual Film Film { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;

}