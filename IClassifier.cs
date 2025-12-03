using System.Drawing;

namespace MLimagemathprocess
{
    // ARAYÜZ (INTERFACE)
    // Amacı: Farklı sınıflandırma türleri eklenirse hepsi bu kurala uymak zorunda olsun.
    public interface IClassifier
    {
        string Predict(Bitmap image);
    }
}