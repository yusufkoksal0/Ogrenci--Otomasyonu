using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2025_12_27_Ornek
{
    internal class Metodlar
    {
        public static string GetString(string metin, int min, int max)// "Öğrenci Adı: ", 2, 15
        {
            string txt = string.Empty;
            bool hata = false;
            do
            {
                Console.Write(metin);
                txt = Console.ReadLine();
                if (string.IsNullOrEmpty(txt))
                {
                    Console.WriteLine("Boş değer girilemez");
                    hata = true;
                }
                else
                {
                    if (txt.Length < min || txt.Length > max)// 16
                    {
                        Console.WriteLine("Lütfen min. {0}, max. {1} uzunlukta bir metin giriniz", min, max);
                        hata = true;
                    }
                    else
                    {
                        hata = false;
                    }
                }
            }
            while (hata);
            return txt;
        }

        public static int GetInt(string metin, int min = int.MinValue, int max = int.MaxValue)
        {
            int sayi = 0;
            bool hata = false;
            do
            {
                Console.Write(metin);
                try
                {
                    sayi = int.Parse(Console.ReadLine());
                    if (sayi >= min && sayi <= max)// min=0, max=100 => 45
                    {
                        hata = false;
                    }
                    else
                    {
                        Console.WriteLine("Lütfen min. {0}, max. {1} arasında bir değer giriniz", min, max);
                        hata = true;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    hata = true;
                }
            }
            while (hata);
            return sayi;
        }

        public static double GetDouble(string metin, double min = double.MinValue, double max = double.MaxValue)
        {
            double sayi = 0;
            bool hata = false;
            do
            {
                Console.Write(metin);
                try
                {
                    sayi = double.Parse(Console.ReadLine());
                    if (sayi >= min && sayi <= max)
                    {
                        hata = false;
                    }
                    else
                    {
                        Console.WriteLine("Lütfen min. {0}, max. {1} arasında bir değer giriniz", min, max);
                        hata = true;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    hata = true;
                }
            }
            while (hata);
            return sayi;
        }

        public static DateTime GetDateTime(string metin, int minYear, int maxYear)
        {
            DateTime tarih = DateTime.Now;
            bool hata = false;
            do
            {
                Console.Write(metin);
                try
                {
                    tarih = DateTime.Parse(Console.ReadLine());
                    if (tarih.Year >= minYear && tarih.Year <= maxYear)
                    {
                        hata = false;
                    }
                    else
                    {
                        Console.WriteLine("Lütfen {0} ile {1} yılları arasında bir tarih giriniz", minYear, maxYear);
                        hata = true;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    hata = true;
                }
            }
            while (hata);
            return tarih;
        }
    }
}
