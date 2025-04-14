using System;
using System.Collections.Generic;

namespace AbanPay.Domain.Entities;

public partial class TempLogin
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool CheckPassword(string requestPassword)
    {
        return Password == requestPassword;
    }   
}
