using System;

namespace MauiApp2;

public partial class RenkSecici : ContentPage
{
	public RenkSecici()
	{
		InitializeComponent();
        UpdateColor();
	}

    /// Slider değerleri değiştiğinde çalışır.
    /// Arka plan rengini ve hex kodunu günceller.
    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateColor();
    }

    /// Mevcut slider değerlerine göre rengi oluşturur ve uygular.
    private void UpdateColor()
    {
        // Slider'lar henüz oluşmamışsa çık
        if (RedSlider == null || GreenSlider == null || BlueSlider == null)
            return;

        int red = (int)RedSlider.Value;
        int green = (int)GreenSlider.Value;
        int blue = (int)BlueSlider.Value;

        // Rengi oluştur
        Color color = Color.FromRgb(red, green, blue);

        // Sayfa arka planını güncelle
        this.BackgroundColor = color;

        // Hex kodunu güncelle (#RRGGBB formatı)
        string hexCode = color.ToHex();
        HexCodeLabel.Text = hexCode;
        
        // HexCodeLabel her zaman beyaz zemin üzerinde olduğu için metin rengi siyah kalmalı.
        // Dinamik renk değişimi kaldırıldı.
    }

    /// Renk kodunu panoya kopyalar.
    private async void OnCopyClicked(object sender, EventArgs e)
    {
        string colorCode = HexCodeLabel.Text;
        await Clipboard.SetTextAsync(colorCode);
        await DisplayAlert("Kopyalandı", $"{colorCode} panoya kopyalandı.", "Tamam");
    }
    /// Rastgele bir renk oluşturur ve slider'lara atar.
    private void OnRandomClicked(object sender, EventArgs e)
    {
        Random random = new Random();
        RedSlider.Value = random.Next(0, 256);
        GreenSlider.Value = random.Next(0, 256);
        BlueSlider.Value = random.Next(0, 256);
        
    }
}
