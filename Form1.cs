using System.Speech.Recognition;
using System.Globalization;

namespace speech_to_text;

public partial class Form1 : Form
{
    private SpeechRecognitionEngine? recognizer;
    private bool isRecognizing = false;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            CultureInfo? selectedCulture = null;
            string cultureName = "";

            // Önce Türkçe'yi dene
            try
            {
                CultureInfo turkishCulture = new CultureInfo("tr-TR");
                recognizer = new SpeechRecognitionEngine(turkishCulture);
                selectedCulture = turkishCulture;
                cultureName = "Türkçe";
            }
            catch
            {
                // Türkçe yoksa İngilizce'yi dene
                try
                {
                    CultureInfo englishCulture = new CultureInfo("en-US");
                    recognizer = new SpeechRecognitionEngine(englishCulture);
                    selectedCulture = englishCulture;
                    cultureName = "İngilizce (English)";
                }
                catch
                {
                    // İngilizce de yoksa varsayılan recognizer'ı kullan
                    recognizer = new SpeechRecognitionEngine();
                    selectedCulture = recognizer.RecognizerInfo.Culture;
                    cultureName = selectedCulture.DisplayName;
                }
            }

            if (recognizer == null)
            {
                throw new Exception("Ses tanıma motoru başlatılamadı.");
            }
            
            // Tüm dil gramerini yükle (serbest konuşma)
            DictationGrammar grammar = new DictationGrammar();
            grammar.Name = "Dictation Grammar";
            grammar.Enabled = true;
            recognizer.LoadGrammar(grammar);

            // Olayları bağla
            recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
            recognizer.SpeechRecognitionRejected += Recognizer_SpeechRecognitionRejected;
            recognizer.RecognizeCompleted += Recognizer_RecognizeCompleted;

            // Mikrofonu ses kaynağı olarak ayarla
            recognizer.SetInputToDefaultAudioDevice();

            lblDurum.Text = $"✅ Hazır ({cultureName}). Başlatmak için 🎤 Başlat butonuna tıklayın.";
            lblDurum.ForeColor = Color.FromArgb(39, 174, 96);

            // Türkçe değilse kullanıcıyı bilgilendir
            if (selectedCulture != null && selectedCulture.Name != "tr-TR")
            {
                MessageBox.Show(
                    $"Türkçe dil paketi bulunamadı.\n\n" +
                    $"Uygulama {cultureName} dili ile çalışacak.\n\n" +
                    $"Türkçe kullanmak için:\n" +
                    $"Ayarlar → Saat ve Dil → Dil → Türkçe ekle → Konuşma tanıma paketini indirin",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Ses tanıma başlatılamadı:\n{ex.Message}\n\n" +
                "Lütfen sisteminizde mikrofon ve konuşma tanıma paketi yüklü olduğundan emin olun.",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            
            btnBaslat.Enabled = false;
            lblDurum.Text = "❌ Ses tanıma başlatılamadı!";
            lblDurum.ForeColor = Color.FromArgb(231, 76, 60);
        }
    }

    private void btnBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            if (recognizer != null && !isRecognizing)
            {
                // Sürekli dinlemeye başla
                recognizer.RecognizeAsync(RecognizeMode.Multiple);
                isRecognizing = true;

                btnBaslat.Enabled = false;
                btnDurdur.Enabled = true;
                lblDurum.Text = "🎤 Dinleniyor... Konuşabilirsiniz.";
                lblDurum.ForeColor = Color.FromArgb(231, 76, 60);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dinleme başlatılamadı: {ex.Message}", "Hata", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDurdur_Click(object? sender, EventArgs e)
    {
        try
        {
            if (recognizer != null && isRecognizing)
            {
                recognizer.RecognizeAsyncStop();
                isRecognizing = false;

                btnBaslat.Enabled = true;
                btnDurdur.Enabled = false;
                lblDurum.Text = "⏹ Durduruldu. Tekrar başlatabilirsiniz.";
                lblDurum.ForeColor = Color.FromArgb(149, 165, 166);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dinleme durdurulamadı: {ex.Message}", "Hata", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        txtSonuc.Clear();
        lblDurum.Text = "🗑 Metin temizlendi.";
        lblDurum.ForeColor = Color.FromArgb(52, 152, 219);
    }

    private void Recognizer_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        // Güven seviyesi kontrolü (0.0 - 1.0 arası)
        if (e.Result.Confidence > 0.5)
        {
            string recognizedText = e.Result.Text;
            
            // UI thread'inde güvenli bir şekilde textbox'ı güncelle
            if (txtSonuc.InvokeRequired)
            {
                txtSonuc.Invoke(new Action(() =>
                {
                    txtSonuc.AppendText(recognizedText + " ");
                }));
            }
            else
            {
                txtSonuc.AppendText(recognizedText + " ");
            }

            // Durum güncellemesi
            if (lblDurum.InvokeRequired)
            {
                lblDurum.Invoke(new Action(() =>
                {
                    lblDurum.Text = $"✅ Tanındı: \"{recognizedText}\" (Güven: {(e.Result.Confidence * 100):F0}%)";
                    lblDurum.ForeColor = Color.FromArgb(39, 174, 96);
                }));
            }
            else
            {
                lblDurum.Text = $"✅ Tanındı: \"{recognizedText}\" (Güven: {(e.Result.Confidence * 100):F0}%)";
                lblDurum.ForeColor = Color.FromArgb(39, 174, 96);
            }
        }
    }

    private void Recognizer_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
    {
        if (lblDurum.InvokeRequired)
        {
            lblDurum.Invoke(new Action(() =>
            {
                lblDurum.Text = "⚠ Anlaşılamadı. Lütfen daha net konuşun.";
                lblDurum.ForeColor = Color.FromArgb(243, 156, 18);
            }));
        }
        else
        {
            lblDurum.Text = "⚠ Anlaşılamadı. Lütfen daha net konuşun.";
            lblDurum.ForeColor = Color.FromArgb(243, 156, 18);
        }
    }

    private void Recognizer_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        isRecognizing = false;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (recognizer != null)
            {
                recognizer.RecognizeAsyncStop();
                recognizer.Dispose();
                recognizer = null;
            }
            
            components?.Dispose();
        }
        base.Dispose(disposing);
    }
}
