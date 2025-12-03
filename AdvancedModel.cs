using System;
using System.Drawing;

namespace MLimagemathprocess
{
    // Özellikleri paketlemek için yapı (Struct)
    public struct ResimOzellikleri
    {
        public double R_Ortalama;
        public double G_Ortalama;
        public double B_Ortalama;
        public double Parlaklik;
        public double StandartSapma; // İstenen İstatistiksel Özellik
    }

    public class AdvancedModel : IClassifier
    {
        public string Predict(Bitmap image)
        {
            // 1. ADIM: Özellikleri Çıkar (Feature Engineering)
            ResimOzellikleri ozellikler = OzellikleriHesapla(image);

            // 2. ADIM: ML Karar Mekanizması
            // Standart Sapma yüksekse resimde çok renk değişimi vardır (Fotoğraf gibi)
            // Düşükse renkler düzdür (Çizim veya Düz Renk gibi)
            string tahmin = "";
            if (ozellikler.StandartSapma > 20)
                tahmin = "Karmaşık Fotoğraf (Yüksek Varyans)";
            else
                tahmin = "Düz Çizim/Vektör (Düşük Varyans)";

            return $"TAHMİN: {tahmin}\n" +
                   $"----------------------\n" +
                   $"Ort. Parlaklık: {ozellikler.Parlaklik:F2}\n" +
                   $"Standart Sapma: {ozellikler.StandartSapma:F2}\n" +
                   $"RGB Ortalamaları: R:{ozellikler.R_Ortalama:F0} G:{ozellikler.G_Ortalama:F0} B:{ozellikler.B_Ortalama:F0}";
        }

        // MATEMATİKSEL HESAPLAMALAR (MATH + FEATURE ENGINEERING)
        public ResimOzellikleri OzellikleriHesapla(Bitmap bmp)
        {
            double topR = 0, topG = 0, topB = 0, topParlaklik = 0;
            int pixelSayisi = 0;

            // 1. Döngü: Ortalamaları Bul
            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color p = bmp.GetPixel(x, y);
                    topR += p.R;
                    topG += p.G;
                    topB += p.B;
                    topParlaklik += (p.R + p.G + p.B) / 3.0;
                    pixelSayisi++;
                }
            }

            ResimOzellikleri sonuc = new ResimOzellikleri();
            sonuc.R_Ortalama = topR / pixelSayisi;
            sonuc.G_Ortalama = topG / pixelSayisi;
            sonuc.B_Ortalama = topB / pixelSayisi;
            sonuc.Parlaklik = topParlaklik / pixelSayisi;

            // 2. Döngü: Standart Sapma Hesabı (Varyans)
            double karelerToplami = 0;
            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color p = bmp.GetPixel(x, y);
                    double pParlaklik = (p.R + p.G + p.B) / 3.0;
                    // (Değer - Ortalama)'nın karesi
                    karelerToplami += Math.Pow(pParlaklik - sonuc.Parlaklik, 2);
                }
            }
            sonuc.StandartSapma = Math.Sqrt(karelerToplami / pixelSayisi);

            return sonuc;
        }

        // GÖRÜNTÜ İŞLEME: GRİ TONLAMA (GRAYSCALE)
        public Bitmap GriyeCevir(Bitmap original)
        {
            Bitmap griResim = new Bitmap(original.Width, original.Height);

            for (int x = 0; x < original.Width; x++)
            {
                for (int y = 0; y < original.Height; y++)
                {
                    Color p = original.GetPixel(x, y);
                    // İnsan gözüne uygun gri ton formülü
                    int griDeger = (int)((p.R * 0.3) + (p.G * 0.59) + (p.B * 0.11));
                    griResim.SetPixel(x, y, Color.FromArgb(griDeger, griDeger, griDeger));
                }
            }
            return griResim;
        }
    }
}