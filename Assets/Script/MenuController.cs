using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [Header("Visual Karakter")]
    public Sprite spriteSanta; // Seret gambar Santa ke sini
    public Sprite spriteGinger; // Seret gambar Ginger ke sini

    [Header("UI Player 1")]
    public Image gambarP1;
    private bool p1IsSanta = true; // Status P1 (Awalnya Santa)

    [Header("UI Player 2")]
    public Image gambarP2;
    private bool p2IsGinger = true; // Status P2 (Awalnya Ginger)

    [Header("Scene")]
    public string namaSceneGame = "Level1"; // Ganti dengan nama scene game kamu

    // --- FUNGSI TOMBOL P1 ---
    public void GantiKarakterP1()
    {
        p1IsSanta = !p1IsSanta; // Balik status (True jadi False, False jadi True)
        UpdateGambar();
    }

    // --- FUNGSI TOMBOL P2 ---
    public void GantiKarakterP2()
    {
        p2IsGinger = !p2IsGinger; // Balik status
        UpdateGambar();
    }

    void UpdateGambar()
    {
        // Logika P1: Kalau p1IsSanta true, pakai gambar Santa. Kalau false, pakai Ginger.
        if (p1IsSanta) gambarP1.sprite = spriteSanta;
        else gambarP1.sprite = spriteGinger;

        // Logika P2: Kebalikan, kalau p2IsGinger true, pakai Ginger.
        if (p2IsGinger) gambarP2.sprite = spriteGinger;
        else gambarP2.sprite = spriteSanta;
    }

    // --- FUNGSI TOMBOL MAIN ---
    public void MainSekarang()
    {
        // 1. Simpan Pilihan ke GameData biar dibawa ke scene sebelah
        GameData.p1PakaiSanta = p1IsSanta;
        
        // P2 pakai Santa kalau p2IsGinger FALSE
        GameData.p2PakaiSanta = !p2IsGinger; 

        // 2. Pindah Scene
        SceneManager.LoadScene(namaSceneGame);
    }
}