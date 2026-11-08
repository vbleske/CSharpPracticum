namespace PersonalDataBank.Models;
public sealed class Client
{
    public long Id { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public DateTime BirthDate { get; set; } = DateTime.Today.AddYears(-18);
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public int StatusId { get; set; } = 1;
    public string StatusName { get; set; } = "";
    public string FullName => string.Join(" ", new[] { LastName, FirstName, MiddleName }.Where(s => s.Length > 0));
    public string ClientNumber => $"КЛ-{Id:000000}";
    public int Age
    {
        get
        {
            int years = DateTime.Today.Year - BirthDate.Year;
            return DateTime.Today < BirthDate.AddYears(years) ? years - 1 : years;
        }
    }
}
