using System;

namespace MauiApp2;

public partial class VkiHesaplama : ContentPage
{
	public VkiHesaplama()
	{
		InitializeComponent();
        // İlk açılışta hesaplama yapması için
        CalculateBMI();
	}

    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        CalculateBMI();
    }

    /// Vücut Kitle İndeksini hesaplar ve sonucu ekrana yazar.
    /// Formül: Kilo / (Boy * Boy) [Boy metre cinsinden]
    private void CalculateBMI()
    {
        // Slider'lar henüz oluşmamışsa işlem yapma
        if (WeightSlider == null || HeightSlider == null)
            return;

        double weight = WeightSlider.Value;
        double heightCm = HeightSlider.Value;
        double heightM = heightCm / 100; // cm'yi metreye çevir

        // VKİ Hesaplama
        double bmi = weight / (heightM * heightM);

        // Sonucu göster
        ResultLabel.Text = bmi.ToString("F2");

        // Durum belirleme
        string status = "";
        Color statusColor = Colors.Black;

        if (bmi < 18.5)
        {
            status = "Zayıf";
            statusColor = Colors.Orange;
        }
        else if (bmi >= 18.5 && bmi < 24.9)
        {
            status = "Normal";
            statusColor = Colors.Green;
        }
        else if (bmi >= 25 && bmi < 29.9)
        {
            status = "Fazla Kilolu";
            statusColor = Colors.OrangeRed;
        }
        else
        {
            status = "Obez";
            statusColor = Colors.Red;
        }

        StatusLabel.Text = status;
        StatusLabel.TextColor = statusColor;
    }
}
