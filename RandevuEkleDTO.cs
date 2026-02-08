
public class RandevuEkleDTO
{
    public string? Ad { get; set; }
    public string? Soyad { get; set; }
    public string? Telefon { get; set; }
    public DateTime Tarih { get; set; }
    public int HizmetId { get; set; } // Hangi hizmeti seçtiğini ID ile gönderiyoruz
}