namespace Users.Domain.Entities;

public class User : BaseEntity
{
    public string PhoneNumber { get; private set; }
    public bool IsVerified { get; private set; }

    private User() { }

    public User(string phoneNumber)
    {
        PhoneNumber = phoneNumber;
        IsVerified = false;
    }

    public void Verify()
    {
        IsVerified = true;
    }
}
