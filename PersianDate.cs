using System.Globalization;
namespace PMPaydar;
public static class PersianDate { static readonly PersianCalendar Pc=new(); public static string Today()=>ToPersian(DateTime.Today); public static string ToPersian(DateTime d)=>$"{Pc.GetYear(d):0000}/{Pc.GetMonth(d):00}/{Pc.GetDayOfMonth(d):00}"; }