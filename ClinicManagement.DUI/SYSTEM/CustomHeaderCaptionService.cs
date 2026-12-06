using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Drawing;
using DevExpress.XtraScheduler.Services;
using DevExpress.XtraScheduler.Services.Implementation;
using System;
using System.Globalization;

public class CustomHeaderCaptionService : HeaderCaptionServiceWrapper
{
    private readonly CultureInfo culture =
        new CultureInfo("vi-VN");

    public CustomHeaderCaptionService(IHeaderCaptionService service)
        : base(service)
    {
    }

    public override string GetDayColumnHeaderCaption(DayHeader header)
    {
        DateTime date = header.Interval.Start.Date;

        return string.Format(
            "{0:dd/MM/yyyy} - {1}",
            date,
            culture.DateTimeFormat.GetDayName(date.DayOfWeek)
        );
    }
}