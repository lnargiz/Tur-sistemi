using Repository.Data;
using Repository.UnitOfWork;
using Service.Services;
using Service.DTOs.User;
using TourApp.Controllers;
using TourApp.Helpers.Enums;
using System.Globalization;
using TourApp.Helpers;
using static TourApp.Helpers.Inputs.InputHelper;

namespace TourApp;

public class Program
{
    public static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        UserDto? user = null;
        MainMenu section = MainMenu.Logout;

        Console.WriteLine(
            "Tur rezervasiya sistemi | Tədris proyekti");

        Console.WriteLine(
            "Menyuda 0, əməliyyat daxilində çıxmaq üçün exit yazın.");

        while (true)
        {
            try
            {
                if (user == null)
                {
                    Console.WriteLine(
                        "\n1 Qeydiyyat   2 Daxil ol   0 Çıxış");

                    var choice = (AuthMenu)Choice(
                        "Seçim", 0, 2, menu: true);

                    if (choice == AuthMenu.Exit)
                        return;

                    using var db = Open();

                    var auth = new AuthController(
                        new AuthService(
                            new UnitOfWork(db)));

                    if (choice == AuthMenu.Register)
                        auth.Register();
                    else
                        user = auth.Login();
                }
                else if (section == MainMenu.Logout)
                {
                    Console.WriteLine(
                        $"\n{user.FullName} | 1 Turlar   2 Rezervasiyalar   3 Hesabdan çıx   0 Çıxış");

                    section = (MainMenu)Choice(
                        "Seçim", 0, 3, menu: true);

                    if (section == MainMenu.Exit)
                        return;

                    if (section == MainMenu.Logout)
                        user = null;
                }
                else
                {
                    Console.WriteLine(
                        section == MainMenu.Tours
                            ? "\nTURLAR"
                            : "\nREZERVASİYALAR");

                    Console.WriteLine(
                        "1 Yarat   2 Hamısı   3 ID ilə tap   4 Yenilə   5 Sil");

                    if (section == MainMenu.Tours)
                    {
                        Console.WriteLine(
                            "6 Axtar   7 Filtrlə   8 Boş yerlər   9 Ən çox yer tutulan turlar   0 Geri");
                    }
                    else
                    {
                        Console.WriteLine(
                            "6 Tura görə   7 Axtar   8 Filtrlə   9 Ləğv et   0 Geri");
                    }

                    int number = Choice("Seçim", 0, 9, menu: true);

                    if (number == 0)
                    {
                        section = MainMenu.Logout;
                        continue;
                    }

                    using var db = Open();

                    var work = new UnitOfWork(db);

                    if (section == MainMenu.Tours)
                    {
                        new TourController(
                            new TourService(work))
                            .Execute((TourMenu)number);
                    }
                    else
                    {
                        new BookingController(
                            new BookingService(work),
                            new TourService(work))
                            .Execute((BookingMenu)number);
                    }
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ErrorHandler.Message(ex));
            }
        }
    }

    private static AppDbContext Open()
    {
        return new AppDbContextFactory()
            .CreateDbContext(Array.Empty<string>());
    }
}