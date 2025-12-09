using System;

public class OgrenciTakip
{
    public static void Main(string[] args)
    {
        // 3 öğrenci adı ve notunu tutmak için diziler tanımlanır.
        string[] ogrenciler = new string[3];
        int[] notlar = new int[3];

        Console.WriteLine("Uygulamaya tanımlanan öğrenci sayısı: " + ogrenciler.Length);

        // --- Kullanıcıdan Veri Girişi ---

        // 1. Öğrenci verileri: Adı ve Notu alınıp dizilere atanır.
        Console.Write("Lütfen 1.öğrencinin ismini giriniz: ");
        // ?? "" ile boş (null) girişler yönetilir.
        ogrenciler[0] = Console.ReadLine() ?? "";
        Console.Write($"Lütfen {ogrenciler[0]} öğrencisinin notunu giriniz: ");
        // Girdiyi tam sayıya (int) dönüştürür.
        notlar[0] = Convert.ToInt32(Console.ReadLine());

        // 2. Öğrenci verileri:
        Console.Write("Lütfen 2.öğrencinin ismini giriniz: ");
        ogrenciler[1] = Console.ReadLine() ?? "";
        Console.Write($"Lütfen {ogrenciler[1]} öğrencisinin notunu giriniz: ");
        notlar[1] = Convert.ToInt32(Console.ReadLine());

        // 3. Öğrenci verileri:
        Console.Write("Lütfen 3.öğrencinin ismini giriniz: ");
        ogrenciler[2] = Console.ReadLine() ?? "";
        Console.Write($"Lütfen {ogrenciler[2]} öğrencisinin notunu giriniz: ");
        notlar[2] = Convert.ToInt32(Console.ReadLine());


        // --- Tüm Öğrenci Bilgilerini Görüntüleme ---
        // Dizinin tüm elemanlarını döngü ile dolaşarak öğrenci ve notları ekrana yazar.
        for (int i = 0; i < ogrenciler.Length; i++)
        {
            string ad = ogrenciler[i];
            int not = notlar[i];

            Console.WriteLine($"Öğrenci Adı: {ad}, Notu: {not}");
        }

        // --- Ortalama Hesaplama ---

        // Bütün notları toplayıp, toplam öğrenci sayısına (dizinin uzunluğuna) bölerek ortalamayı bulur.
        // Not: Bu işlem tamsayı bölmesi (integer division) yapar.
        var ortalama = (notlar[0] + notlar[1] + notlar[2]) / notlar.Length;

        Console.WriteLine("Bütün girilen öğrencilerin not ortalaması : " + ortalama);
    }
   
}
