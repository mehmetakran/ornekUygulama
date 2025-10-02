namespace faktoriyelHesaplama
{
    class faktoriyelHesaplama
    {
        static void Main()
        {
            //// Soru 1: 1 ile 10(dahil) arasındaki çift sayıların toplamını for ile bulunuz.
            //int sonuc = 0;
            //for (int i = 1; i <= 10; i++)
            //{
            //    if (i%2==0)
            //    {
            //        sonuc = sonuc + i;

            //    }

            //}
            //Console.WriteLine("Çift sayıların toplamlarının sonucu : "+sonuc);

            // Soru 2 : 1 ile 10(dahil) arasındaki çift sayıların toplamını while ile bulunuz.

            //int sonuc = 0;
            //int i = 0;
            //while(i<=10)
            //{
            //    if(i%2==0)
            //    {
            //        sonuc = sonuc + i;                    
            //    }
            //    i++;
            //}
            //Console.WriteLine("Çift sayıların toplamı : "+sonuc);

            // Soru 3 : 1 ile 10(dahil) arasındaki çift sayıların toplamını while ile bulunuz.

            //int sonuc = 0;
            //int i = 0;

            //do
            //{
            //    if (i % 2 == 0)
            //    {
            //        sonuc = sonuc + i;

            //    }
            //    i++;

            //}
            //while (i <= 10);            
            //Console.WriteLine("Toplam Sonuc : "+sonuc);

            // Soru 4 : 1 ile n arasındakiki 3 ile bölünen sayıların toplamını bulunuz.

            //Console.WriteLine("Bir sayı giriniz...");
            //int sayi=int.Parse(Console.ReadLine());
            //int sonuc = 0;
            //for (int i = 1; i <= sayi; i++)
            //{
            //    if (i%3==0)
            //    {
            //        sonuc = sonuc + i;
            //    }
            //}
            //Console.WriteLine("3'e bölünen sayıların toplamı :"+sonuc);

            // Soru 4 : Klavyeden girilen sayının basamak sayısını bulunuz.

            //Console.WriteLine("Bir sayı giriniz....");
            //int sayi = int.Parse(Console.ReadLine());
            //int basamakSayisi=0;
            //while(sayi!=0)
            //{
            //    sayi = sayi / 10;
            //    basamakSayisi = basamakSayisi + 1;
            //}
            //Console.WriteLine("Basamak Sayısı : " + basamakSayisi);

            // Soru 5 : Klavyeden girilen doğum yılına göre yaş hesabını bulunuz.

            //Console.Write("Doğum yılınızı giriniz : ");
            //int yil=int.Parse(Console.ReadLine());
            //int sonuc = 2025 - yil;
            //Console.WriteLine("Yaşınız : "+sonuc);

            // Soru 6 : Klavyeden girilen sayının asal olup olmadığını bulunuz.

            //Console.Write("Bir sayı giriniz.. : ");
            //int sayi=int.Parse(Console.ReadLine());
            //int pbToplam=0;
            //if(sayi<2)
            //{
            //    Console.WriteLine("Asal Sayılar 2'den başlar .... ");
            //}
            //else
            //{
            //    for (int i = 1; i <= sayi; i++)
            //    {
            //        if (sayi % i == 0)
            //        {
            //            pbToplam = pbToplam + i;
            //        }

            //    }
            //    if (pbToplam == sayi + 1)
            //    {
            //        Console.WriteLine("Sayı Asal");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Sayı Asal değil");
            //    }
            //}

            //int sayi;
            //int deneme = 0;
            //int rastgeleSayi = 0;
            //Random rnd = new Random();
            //rastgeleSayi = rnd.Next(1, 101);

            //do
            //{
            //    deneme++;
            //    Console.Write("Bir sayı giriniz (1-100): ");
            //    sayi = int.Parse(Console.ReadLine());

            //    if (sayi == rastgeleSayi)
            //    {
            //        Console.WriteLine("Tebrikler, doğru tahmin!");
            //    }
            //    else if (sayi > rastgeleSayi)
            //    {
            //        Console.WriteLine("Daha küçük bir sayı girin!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Daha büyük bir sayı girin!");
            //    }

            //}
            //while (rastgeleSayi != sayi);

            //Console.WriteLine(deneme+"denemede bildiniz.");

        }

    }
}