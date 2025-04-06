namespace AbanPay.Domain.Entities;

public partial class TempLogin
{
    public bool CheckPassword(string passwrod)
    {
        return Password == passwrod;
    }
}
