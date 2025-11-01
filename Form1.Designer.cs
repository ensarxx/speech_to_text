#nullable enable
namespace speech_to_text;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer? components = null;

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnBaslat = new Button();
        btnDurdur = new Button();
        txtSonuc = new TextBox();
        lblDurum = new Label();
        btnTemizle = new Button();
        lblBaslik = new Label();
        SuspendLayout();
        // 
        // btnBaslat
        // 
        btnBaslat.BackColor = Color.FromArgb(46, 204, 113);
        btnBaslat.FlatAppearance.BorderSize = 0;
        btnBaslat.FlatStyle = FlatStyle.Flat;
        btnBaslat.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnBaslat.ForeColor = Color.White;
        btnBaslat.Location = new Point(50, 100);
        btnBaslat.Name = "btnBaslat";
        btnBaslat.Size = new Size(150, 50);
        btnBaslat.TabIndex = 0;
        btnBaslat.Text = "🎤 Başlat";
        btnBaslat.UseVisualStyleBackColor = false;
        btnBaslat.Click += btnBaslat_Click;
        // 
        // btnDurdur
        // 
        btnDurdur.BackColor = Color.FromArgb(231, 76, 60);
        btnDurdur.Enabled = false;
        btnDurdur.FlatAppearance.BorderSize = 0;
        btnDurdur.FlatStyle = FlatStyle.Flat;
        btnDurdur.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDurdur.ForeColor = Color.White;
        btnDurdur.Location = new Point(220, 100);
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(150, 50);
        btnDurdur.TabIndex = 1;
        btnDurdur.Text = "⏹ Durdur";
        btnDurdur.UseVisualStyleBackColor = false;
        btnDurdur.Click += btnDurdur_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.BackColor = Color.FromArgb(52, 152, 219);
        btnTemizle.FlatAppearance.BorderSize = 0;
        btnTemizle.FlatStyle = FlatStyle.Flat;
        btnTemizle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnTemizle.ForeColor = Color.White;
        btnTemizle.Location = new Point(390, 100);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(150, 50);
        btnTemizle.TabIndex = 2;
        btnTemizle.Text = "🗑 Temizle";
        btnTemizle.UseVisualStyleBackColor = false;
        btnTemizle.Click += btnTemizle_Click;
        // 
        // txtSonuc
        // 
        txtSonuc.BackColor = Color.White;
        txtSonuc.Font = new Font("Segoe UI", 11F);
        txtSonuc.Location = new Point(50, 180);
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.Size = new Size(700, 300);
        txtSonuc.TabIndex = 3;
        // 
        // lblDurum
        // 
        lblDurum.AutoSize = true;
        lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblDurum.ForeColor = Color.FromArgb(149, 165, 166);
        lblDurum.Location = new Point(50, 490);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(195, 23);
        lblDurum.TabIndex = 4;
        lblDurum.Text = "Hazır. Başlatmak için tıklayın.";
        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBaslik.ForeColor = Color.FromArgb(44, 62, 80);
        lblBaslik.Location = new Point(50, 30);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(350, 41);
        lblBaslik.TabIndex = 5;
        lblBaslik.Text = "🎙 Konuşmayı Metin Yap";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(236, 240, 241);
        ClientSize = new Size(800, 550);
        Controls.Add(lblBaslik);
        Controls.Add(lblDurum);
        Controls.Add(txtSonuc);
        Controls.Add(btnTemizle);
        Controls.Add(btnDurdur);
        Controls.Add(btnBaslat);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Speech to Text - Konuşmayı Metin Yap";
        Load += Form1_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnBaslat = null!;
    private Button btnDurdur = null!;
    private TextBox txtSonuc = null!;
    private Label lblDurum = null!;
    private Button btnTemizle = null!;
    private Label lblBaslik = null!;
}
