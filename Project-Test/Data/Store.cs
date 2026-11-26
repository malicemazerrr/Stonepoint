using Project_Test.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Project_Test.Data;

/// <summary>Data contoh untuk tampilan saja (front end).
/// Semua tanggal relatif ke hari ini, jadi selalu masuk akal.</summary>
public static class Store
{
    public static string CurrentUserName { get; set; } = "Noe";
    public static string CurrentUsername = "noe";
    public static string CurrentEmail = "noe@mail.com";
    public static string CurrentPassword = "password123"; // password demo (login noe / password123)

    public static List<Project> MyProjects { get; } = new();
    public static List<Project> SharedProjects { get; } = new();

    static Store()
    {
        // D(hari, jam, menit): tanggal relatif ke hari ini.
        static DateTime D(int days, int hour = 0, int minute = 0)
            => DateTime.Today.AddDays(days).AddHours(hour).AddMinutes(minute);

        Project P(string title, string client, DateTime deadline, string status, bool shared = false, string owner = "Noe")
            => new() { Title = title, Client = client, Deadline = deadline, Status = status, IsShared = shared, Owner = owner };

        MyProjects.AddRange(new[]
        {
            P("Website Toko Nusa", "Nusa Mart", D(7), "Berjalan"),
            P("Rebranding Kopi Tepi", "PT Kopi Tepi", D(21), "Berjalan"),
            P("Aplikasi Kasir Lite", "Saku Usaha", D(35), "Berjalan"),
            P("Company Profile Aruna", "Aruna Creative", D(-32), "Selesai"),
            P("Social Media Campaign", "Velora", D(-44), "Selesai"),
            P("Portal Reservasi Karya", "Karya Space", D(39), "Berjalan"),
        });
        SharedProjects.AddRange(new[]
        {
            P("Dashboard Inventori", "Nadia Putri", D(15), "Berjalan", true, "Nadia Putri"),
            P("Website Kelas Online", "Raka Studio", D(32), "Berjalan", true, "Raka Studio"),
            P("Identitas Visual Sora", "Dimas Ananta", D(-36), "Selesai", true, "Dimas Ananta"),
        });

        // Detail lengkap untuk proyek pertama (Website Toko Nusa).
        var main = MyProjects[0];
        main.ReceivedDate = D(-62);
        main.TotalCost = 12_000_000m;
        main.PaidAmount = 9_000_000m;
        main.Code = "AB12CD34";
        main.Notes = "Website toko online dengan katalog produk dan checkout.";
        main.ProgressSteps.AddRange(new[]
        {
            new ProgressStep { Number = 4, Title = "Finalisasi halaman checkout", Description = "Halaman checkout selesai, alur konfirmasi pesanan sudah ditinjau.", Date = D(5, 14, 30), PhotoName = "checkout.jpg", Link = "https://stonepoint.app/bukti/checkout" },
            new ProgressStep { Number = 3, Title = "Integrasi katalog produk", Description = "Katalog produk terhubung ke database dan bisa difilter.", Date = D(-1, 10, 15), PhotoName = "katalog.jpg", Link = "https://stonepoint.app/bukti/katalog" },
            new ProgressStep { Number = 2, Title = "Desain halaman utama disetujui", Description = "Klien menyetujui desain halaman utama.", Date = D(-10, 16, 45), PhotoName = "desain-utama.jpg", Link = "https://stonepoint.app/bukti/desain" },
            new ProgressStep { Number = 1, Title = "Proyek dimulai", Description = "Kick-off dan pengumpulan kebutuhan proyek.", Date = D(-62, 9, 0), PhotoName = "kickoff.jpg", Link = "https://stonepoint.app/bukti/kickoff" },
        });
        main.Payments.AddRange(new[]
        {
            new Payment { Type = "DP", Amount = 4_000_000m, Date = D(-24), ProofFile = "transfer-dp.jpg" },
            new Payment { Type = "Pelunasan", Amount = 3_000_000m, Date = D(-3), ProofFile = "transfer-01.jpg" },
            new Payment { Type = "Pelunasan", Amount = 2_000_000m, Date = D(5), ProofFile = "transfer-02.jpg" },
        });
        main.Comments.AddRange(new[]
        {
            new Comment { Author = "Noe", Role = "Pemilik", Date = D(5, 15, 10), Text = "Checkout sudah siap ditinjau. Mohon cek alur konfirmasi pesanannya." },
            new Comment { Author = "Nusa Mart", Role = "Klien", Date = D(5, 16, 2), Text = "Sudah kami cek, tampilannya sesuai. Silakan lanjutkan finalisasi." },
        });

        // Proyek lain: data generik supaya Detail-nya tidak kosong.
        foreach (var p in MyProjects.Skip(1).Concat(SharedProjects))
        {
            p.TotalCost = 8_000_000m; p.PaidAmount = 4_000_000m;
            p.ProgressSteps.Add(new ProgressStep { Number = 1, Title = "Proyek dimulai", Description = "Kick-off proyek.", Date = p.ReceivedDate });
        }
    }

    public static string FormatRupiah(decimal v)
        => "Rp" + v.ToString("N0", new System.Globalization.CultureInfo("id-ID"));
}
