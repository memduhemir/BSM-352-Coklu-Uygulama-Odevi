using System;

namespace MauiApp2;

public partial class KrediHesaplama : ContentPage
{
	public KrediHesaplama()
	{
		InitializeComponent();
	}

    /// Hesapla butonuna tıklandığında çalışır.
    /// Kredi hesaplama işlemlerini gerçekleştirir.
    private void OnCalculateClicked(object sender, EventArgs e)
    {
        // Boş alan kontrolü
        if (string.IsNullOrWhiteSpace(AmountEntry.Text) || string.IsNullOrWhiteSpace(InterestRateEntry.Text))
        {
            DisplayAlert("Hata", "Lütfen tüm alanları doldurunuz.", "Tamam");
            return;
        }

        // Kredi türü seçimi kontrolü
        if (CreditTypePicker.SelectedIndex == -1)
        {
            DisplayAlert("Hata", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        // Sayısal değer kontrolü ve ayrıştırma
        if (double.TryParse(AmountEntry.Text, out double principal) && double.TryParse(InterestRateEntry.Text, out double annualRate))
        {
            // Negatif veya sıfır değer kontrolü
            if (principal <= 0 || annualRate <= 0)
            {
                DisplayAlert("Hata", "Lütfen pozitif değerler giriniz.", "Tamam");
                return;
            }

            // Vade bilgisini Slider'dan al (Yuvarlama işlemi)
            double months = Math.Round(MaturitySlider.Value);
            
            // Aylık faiz oranını hesapla (Yıllık % -> Aylık ondalık)
            double monthlyRate = (annualRate / 12) / 100;

            double monthlyPayment;

            // Faiz oranı 0'dan büyükse standart kredi formülü
            if (monthlyRate > 0)
            {
                // Formül: M = P * [i(1+i)^n] / [(1+i)^n - 1]
                monthlyPayment = principal * (monthlyRate * Math.Pow(1 + monthlyRate, months)) / (Math.Pow(1 + monthlyRate, months) - 1);
            }
            else
            {
                // Faizsiz durum
                monthlyPayment = principal / months;
            }

            // Toplam ödeme tutarı
            double totalPayment = monthlyPayment * months;

            // Sonuçları ekrana yazdır (Para birimi formatında)
            MonthlyPaymentLabel.Text = $"Aylık Taksit: {monthlyPayment:C2}";
            TotalPaymentLabel.Text = $"Toplam Ödeme: {totalPayment:C2}";
            
            // Sonuç alanını görünür yap
            ResultFrame.IsVisible = true;
        }
        else
        {
            DisplayAlert("Hata", "Geçersiz sayısal değer girdiniz.", "Tamam");
        }
    }
}
