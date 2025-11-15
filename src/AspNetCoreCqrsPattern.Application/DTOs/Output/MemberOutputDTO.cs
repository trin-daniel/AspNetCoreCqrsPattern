namespace AspNetCoreCqrsPattern.Application.DTOs.Output;

public class MemberOutputDTO
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Gender { get; set; }
    public string Email { get; set; }

    public MemberOutputDTO(Guid id, string firstName, string lastName, string gender, string email)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Gender = gender;
        Email = email;
    }
}