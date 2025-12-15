using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class MainMenuSplit : MonoBehaviour
{
    [Header("UI Kiri (Player 1)")]
    public TMP_Dropdown dropKiri;
    public Image imgSantaKiri; 
    public Image imgGingerKiri; 
    public Button btnMulaiKiri;

    [Header("UI Kanan (Player 2)")]
    public TMP_Dropdown dropKanan;
    public Image imgSantaKanan; 
    public Image imgGingerKanan; 
    public Button btnMulaiKanan;

    [Header("Aset")]
    public string namaSceneGame = "Level1";

    // Variabel untuk mengecek apakah script sudah jalan
    bool isInitialized = false;

    void Start()
    {
        // ... (Kode Setup Dropdown kamu yang lama tetap sama) ...
        SetupDropdown(dropKiri);
        SetupDropdown(dropKanan);
        
        // Default value 0 ("Pilih Karakter")
        dropKiri.value = 0;
        dropKanan.value = 0;

        // Pastikan interactable false di awal
        btnMulaiKiri.interactable = false;
        btnMulaiKanan.interactable = false;

        StartCoroutine(PaksaTeksAwal());
        isInitialized = true;
    }

    // ... (Fungsi SetupDropdown & PaksaTeksAwal Tetap Sama) ...
    
    IEnumerator PaksaTeksAwal()
    {
        yield return null; 
        if (dropKiri.captionText != null) dropKiri.captionText.text = "Pilih Karakter";
        if (dropKanan.captionText != null) dropKanan.captionText.text = "Pilih Karakter";
    }

    void SetupDropdown(TMP_Dropdown dropdown)
    {
        dropdown.ClearOptions();
        dropdown.options.Add(new TMP_Dropdown.OptionData("Pilih Karakter")); // Index 0
        dropdown.options.Add(new TMP_Dropdown.OptionData("Santa"));          // Index 1
        dropdown.options.Add(new TMP_Dropdown.OptionData("Ginger"));         // Index 2
        dropdown.RefreshShownValue();
    }

    void Update()
    {
        if (!isInitialized) return;

        // 1. Jaga Teks "Pilih Karakter" (Kosmetik)
        if (dropKiri.value == 0 && dropKiri.captionText.text != "Pilih Karakter")
             dropKiri.captionText.text = "Pilih Karakter";
        if (dropKanan.value == 0 && dropKanan.captionText.text != "Pilih Karakter")
             dropKanan.captionText.text = "Pilih Karakter";

        // 2. VALIDASI UTAMA (LOGIKA BARU DISINI)
        CekValidasiStart();
    }

    // --- FUNGSI BARU UNTUK CEK KARAKTER KEMBAR ---
    void CekValidasiStart()
    {
        int p1 = dropKiri.value;
        int p2 = dropKanan.value;

        // Syarat 1: Keduanya tidak boleh di Index 0 ("Pilih Karakter")
        bool p1SudahPilih = (p1 != 0);
        bool p2SudahPilih = (p2 != 0);

        // Syarat 2: Pilihan mereka TIDAK BOLEH SAMA
        bool karakterBerbeda = (p1 != p2);

        // GABUNGKAN SYARAT
        if (p1SudahPilih && p2SudahPilih && karakterBerbeda)
        {
            // Kondisi Valid: Nyalakan Tombol
            btnMulaiKiri.interactable = true;
            btnMulaiKanan.interactable = true;
        }
        else
        {
            // Kondisi Tidak Valid: Matikan Tombol
            btnMulaiKiri.interactable = false;
            btnMulaiKanan.interactable = false;
            
            // Opsional: Kamu bisa print debug untuk cek
            // if (p1 == p2 && p1 != 0) Debug.Log("Karakter Kembar Terdeteksi!");
        }
    }

    // Fungsi Dropdown Changed bisa dikosongkan atau dihapus 
    // karena logika tombol sudah dihandle oleh Update -> CekValidasiStart()
    public void OnDropdownKiriChanged() { }
    public void OnDropdownKananChanged() { }

    public void MulaiGame()
    {
        // Double check keamanan sebelum pindah scene
        if (dropKiri.value == 0 || dropKanan.value == 0 || dropKiri.value == dropKanan.value) return;

        // Logika simpan data (Sesuaikan Index karena 0 sekarang "Pilih Karakter")
        // Index 1 = Santa, Index 2 = Ginger
        
        // P1
        if (dropKiri.value == 1) GameData.p1PakaiSanta = true; // Santa
        else GameData.p1PakaiSanta = false; // Ginger

        // P2
        if (dropKanan.value == 1) GameData.p2PakaiSanta = true; 
        else GameData.p2PakaiSanta = false;

        SceneManager.LoadScene(namaSceneGame);
    }
}