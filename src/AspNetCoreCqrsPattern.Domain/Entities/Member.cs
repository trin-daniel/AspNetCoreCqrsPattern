using System.Text.RegularExpressions;
using AspNetCoreCqrsPattern.Domain.Enums;
using AspNetCoreCqrsPattern.Domain.Exceptions;

namespace AspNetCoreCqrsPattern.Domain.Entities;

public sealed class Member : Entity
{
    private const int MinNameLength = 2;
    private const int MaxNameLength = 50;

    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9!#$%&'*+\-/=?^_`{|}~.]+@[a-zA-Z0-9]([a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(\.[a-zA-Z0-9]([a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Gender Gender { get; private set; }
    public string Email { get; private set; }

    private Member(Guid id, string firstName, string lastName, Gender gender, string email)
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Gender = gender;
        Email = email;
    }

    public static Member Create(
        Guid id,
        string firstName,
        string lastName,
        Gender gender,
        string email)
    {
        ValidateName(firstName);
        ValidateName(lastName);
        ValidateEmail(email);

        return new Member(id, firstName.Trim(), lastName.Trim(), gender, email.Trim().ToLowerInvariant());
    }

    public void UpdateName(string firstName, string lastName)
    {
        ValidateName(firstName);
        ValidateName(lastName);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        MarkAsUpdated();
    }

    public void UpdateEmail(string email)
    {
        ValidateEmail(email);

        Email = email.Trim().ToLowerInvariant();
        MarkAsUpdated();
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new NameCannotBeEmptyException("O nome não pode ser vazio ou nulo.");
        }

        var trimmedName = name.Trim();

        switch (trimmedName.Length)
        {
            case < MinNameLength:
                throw new NameTooShortException(MinNameLength);
            case > MaxNameLength:
                throw new NameTooLongException(MaxNameLength);
        }
    }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new EmptyEmailException();
        }

        if (!EmailRegex.IsMatch(email))
        {
            throw new InvalidEmailFormatException();
        }
    }
}