namespace _2025_12_27_Ornek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsoleKey cevap;
            do
            {
                Console.Clear();
                Console.WriteLine("Öğrenci Kayıt Otomasyonu");
                Console.WriteLine("--------------------------");
                Console.WriteLine("1- Öğrenci ekle");
                Console.WriteLine("2- Öğrencileri listele");
                Console.WriteLine("3- Öğrenci sil");
                Console.WriteLine("4- Öğrencilerin Genel Not Ortalaması");
                Console.WriteLine("5- Öğrencilerin Yaş Ortalaması");
                Console.WriteLine("6- Öğrenci Sayısı");
                Console.WriteLine("0- Çıkış");
                Console.WriteLine();
                Console.WriteLine("Hangi İşlemi yapmak istersiniz? ");
                cevap = Console.ReadKey().Key;
                Menu.Islemler(cevap);
            }
            while (cevap != ConsoleKey.NumPad0 && cevap != ConsoleKey.D0);

            Console.WriteLine("Programı kullandığınız için teşekkür ederiz");
            Console.WriteLine("kapatmak için bir tuşa basınız");


            Console.ReadKey();
        }
    }
}
