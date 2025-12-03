using System.Drawing; // Resim işlemleri için şart

namespace MLimagemathprocess
{
    // KALITIM (INHERITANCE): IClassifier arayüzünden türetiyoruz.
    public class BrightnessClassifier : IClassifier
    {
        // MAKİNE ÖĞRENMESİ (ML) KURALI:
        // Ortalama parlaklık 100'ün altındaysa "Karanlık", üstündeyse "Aydınlık" diyeceğiz.
        private const double ESIK_DEGERI = 100.0;

        public string Predict(Bitmap image)
        {
            double toplamParlaklik = 0;
            int pikselSayisi = 0;

            // GÖRÜNTÜ İŞLEME (IMAGE PROCESS):
            // Resmin her bir pikselini (noktasını) tek tek geziyoruz.
            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    // O anki pikselin rengini al
                    Color pixelColor = image.GetPixel(x, y);

                    // MATEMATİK (MATH):
                    // Bir rengin parlaklığını hesaplamak için R, G ve B değerlerinin ortalamasını alırız.
                    // Formül: (Red + Green + Blue) / 3
                    double parlaklik = (pixelColor.R + pixelColor.G + pixelColor.B) / 3.0;

                    toplamParlaklik += parlaklik;
                    pikselSayisi++;
                }
            }

            // MATEMATİK: Genel ortalamayı bul
            double ortalamaParlaklik = toplamParlaklik / pikselSayisi;

            // ML (SINIFLANDIRMA - KARAR VERME):
            // Çıkan matematiksel sonuca göre bilgisayar bir tahminde bulunuyor.
            if (ortalamaParlaklik < ESIK_DEGERI)
            {
                return $"Sonuç: KARANLIK/GECE (Değer: {ortalamaParlaklik:F2})";
            }
            else
            {
                return $"Sonuç: AYDINLIK/GÜNDÜZ (Değer: {ortalamaParlaklik:F2})";
            }
        }
    }
}