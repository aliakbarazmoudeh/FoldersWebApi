using System.Globalization;

namespace AbanPay.Application.Common.Services;

public static class PersianCalenderService
{

    public static DateTime GetDateTimeNow()
    {
        DateTime now = DateTime.Now;
        PersianCalendar pc = new PersianCalendar();
        int year = pc.GetYear(now);
        int month = pc.GetMonth(now);
        int day = pc.GetDayOfMonth(now);
        string persianDateTimeString = $"{year}/{month}/{day}T{now.Hour}:{now.Minute}:{now.Second}";
        bool result = DateTime.TryParse(persianDateTimeString, out DateTime persianDateTime);
        if (result is true)
            return persianDateTime;
        else
            throw new InvalidCastException(
                "PersianCalenderService/GetDateTimeNow(): Can not Convert persian date time string to persian date time");
    }

    public static DateTime GetNexMonthFromNow()
    {
        return GetDateTimeNow().AddMonths(1);
    }

    public static bool isValidDate()
    {

        var pc = new PersianCalendar();
        
        
        return true;
    }

}
