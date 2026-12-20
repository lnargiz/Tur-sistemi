namespace Service.Helpers.Constants;

public static class Messages
{
    public const string Empty = "Uyğun məlumat tapılmadı.";

    public static string TourMissing(int id) =>
        $"{id} nömrəli tur tapılmadı.";

    public static string BookingMissing(int id) =>
        $"{id} nömrəli rezervasiya tapılmadı.";

    public const string DuplicateTour =
        "Eyni ad, istiqamət, tarix, qiymət və tutumla tur artıq var.";

    public const string DuplicateEmail =
        "Bu e-poçt artıq qeydiyyatdan keçib.";

    public const string LoginError =
        "E-poçt və ya şifrə yanlışdır";

    public const string Past =
        "Keçmiş tarix seçmək olmaz.";

    public const string Number =
        "1 ilə 2147483647 arasında tam ədəd yazın.";

    public const string Range =
        "Başlanğıc tarixi son tarixdən böyük ola bilməz.";

    public const string Invalid =
        "Menyudakı nömrələrdən birini seçin.";

    public const string Success =
        "Əməliyyat uğurla tamamlandı.";
}