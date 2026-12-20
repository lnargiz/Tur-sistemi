using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using TourApp.Helpers.Exceptions;
using System.Text.Json;

namespace TourApp.Helpers;

public static class ErrorHandler
{
    public static string Message(Exception error)
    {
        if (error is InputCancelledException || error is AppException)
            return error.Message;

        if (error is FileNotFoundException ||
            error is DirectoryNotFoundException)
            return "TourApp/appsettings.json faylını yoxlayın.";

        if (error is JsonException ||
            error is KeyNotFoundException ||
            error is ArgumentException)
            return "appsettings.json faylında bağlantı məlumatlarını yoxlayın.";

        Exception? cause = error;

        while (cause != null && cause is not SqlException)
            cause = cause.InnerException;

        if (cause is SqlException sql)
        {
            switch (sql.Number)
            {
                case 2601:
                case 2627:
                    if (sql.Message.Contains("UX_Tours_Details"))
                        return Messages.DuplicateTour;

                    if (sql.Message.Contains("IX_Users_Email"))
                        return Messages.DuplicateEmail;

                    return "Bu məlumat artıq mövcuddur.";

                case 18456:
                    return "Bazaya giriş alınmadı. SQL istifadəçi adını və şifrəsini yoxlayın.";

                case 4060:
                    return "Bazaya giriş mümkün deyil. Baza adını və icazələri yoxlayın.";

                case 208:
                    return "Cədvəllər tapılmadı. Migration tətbiq edin.";

                case 547:
                    return "Əlaqəli qeydlər dəyişib. Məlumatları yenidən yoxlayın.";

                case 1205:
                    return "Eyni vaxtda başqa əməliyyat aparılıb. Yenidən cəhd edin.";

                case -2:
                    return "Bazanın cavab verməsi üçün ayrılan vaxt bitdi.";

                default:
                    return "Baza ilə əməliyyat alınmadı. Docker və SQL bağlantısını yoxlayın.";
            }
        }

        if (error is DbUpdateException)
            return "Dəyişiklik saxlanmadı. Məlumatları yoxlayın.";

        return "Əməliyyat baş tutmadı. Məlumatları və baza bağlantısını yoxlayın.";
    }
}