public partial class Person
{
    public int Id { get; set; }
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public DateTime DateOfBirth { get; set; }

    public virtual ICollection<FilmCast> FilmCasts { get; set; } = new List<FilmCast>();

}