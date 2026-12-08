namespace VetKlinik.Core.Entities;

public class CalismaSaati
{
    public int Id { get; set; }
    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }
    public DayOfWeek Gun { get; set; }
    public TimeOnly Acilis { get; set; }
    public TimeOnly Kapanis { get; set; }
}
