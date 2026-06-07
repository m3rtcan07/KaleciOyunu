using UnityEngine;
using TMPro;

public class PuanYonetici : MonoBehaviour
{
    public static PuanYonetici Instance;
    public TextMeshProUGUI puanText;
    public TextMeshProUGUI mesajText;
    public TextMeshProUGUI sayacText;
    public int topSayisi = 10;

    private int puan = 0;
    private int kalan;

    void Awake() { Instance = this; kalan = topSayisi; }
    void Start()  { Guncelle(); }

    public void PuanDegistir(int miktar, string mesaj)
    {
        puan  += miktar;
        kalan--;
        Guncelle();
        MesajGoster(mesaj);
        if (kalan <= 0) OyunBitti();
    }

    void Guncelle()
    {
        if (puanText  != null) puanText.text  = "PUAN: " + puan;
        if (sayacText != null) sayacText.text = "KALAN: " + kalan;
    }

    void MesajGoster(string m)
    {
        if (mesajText != null)
        {
            mesajText.text = m;
            CancelInvoke("Temizle");
            Invoke("Temizle", 1.5f);
        }
    }

    void Temizle()   { if (mesajText != null) mesajText.text = ""; }
    void OyunBitti() { MesajGoster("OYUN BİTTİ! Puan: " + puan); Time.timeScale = 0; }
}