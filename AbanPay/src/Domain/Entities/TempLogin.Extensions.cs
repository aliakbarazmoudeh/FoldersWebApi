namespace AbanPay.Domain.Entities;

public partial class TempLogin
{
    public bool CheckPassword(string password)
    {
        return Password == password;
    }
}
