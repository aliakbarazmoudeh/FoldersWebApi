namespace AbanPay.Web.Controllers;

public class TimeStamp
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class Model(TimeStamp timestamp)
{
    private readonly TimeStamp _timestamp = timestamp;

    public DateTime CreatedAt
    {
        get { return _timestamp.CreatedAt; }
        set { _timestamp.CreatedAt = value; }
    }

    public DateTime UpdatedAt
    {
        get { return _timestamp.UpdatedAt; }
        set { _timestamp.UpdatedAt = value; }
    }
}

public class Test
{
}
