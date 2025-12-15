using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviour
{
    [Header("Aset Gambar")]
    public Sprite spriteSanta;
    public Sprite spriteGinger;
    // Sprite tanya dihapus, kita tidak butuh lagi

    [Header("UI Player 1")]
    public Image previewP1;
    public GameObject popUpP1;
    public Button btnMain;

    [Header("UI Player 2")]
    public Image previewP2;
    public GameObject popUpP2;

    private int p1Pilihan = 0;
    private int p2Pilihan = 0;
    
    public string namaSceneGame = "Level1";

    void Start()
    {
        // AWAL GAME: Bikin kedua gambar jadi TRANSPARAN (Hilang)
        // Color(r, g, b, alpha). 0 artinya transparan.
        previewP1.color = new Color(1, 1, 1, 0); 
        previewP2.color = new Color(1, 1, 1, 0);

        btnMain.interactable = false;
    }

    // --- LOGIKA PLAYER 1 ---
    public void BukaPopUpP1() { popUpP1.SetActive(true); }
    
    public void PilihSantaP1()
    {
        p1Pilihan = 1;
        UpdateGambarP1(spriteSanta); // Panggil fungsi update gambar
        CekSiapMain();
    }
    
    public void PilihGingerP1()
    {
        p1Pilihan = 2;
        UpdateGambarP1(spriteGinger);
        CekSiapMain();
    }

    // Fungsi khusus untuk memunculkan gambar P1
    void UpdateGambarP1(Sprite gambarBaru)
    {
        previewP1.sprite = gambarBaru;
        previewP1.color = Color.white; // Ubah jadi PUTIH PENUH (Jelas/Tidak Transparan)
        popUpP1.SetActive(false);
    }

    // --- LOGIKA PLAYER 2 ---
    public void BukaPopUpP2() { popUpP2.SetActive(true); }

    public void PilihSantaP2()
    {
        p2Pilihan = 1;
        UpdateGambarP2(spriteSanta);
        CekSiapMain();
    }

    public void PilihGingerP2()
    {
        p2Pilihan = 2;
        UpdateGambarP2(spriteGinger);
        CekSiapMain();
    }

    // Fungsi khusus untuk memunculkan gambar P2
    void UpdateGambarP2(Sprite gambarBaru)
    {
        previewP2.sprite = gambarBaru;
        previewP2.color = Color.white; // Ubah jadi PUTIH PENUH
        popUpP2.SetActive(false);
    }

    // --- CEK DAN MAIN ---
    void CekSiapMain()
    {
        if (p1Pilihan != 0 && p2Pilihan != 0)
        {
            btnMain.interactable = true;
        }
    }

    public void MainSekarang()
    {
        GameData.p1PakaiSanta = (p1Pilihan == 1);
        GameData.p2PakaiSanta = (p2Pilihan == 1);
        SceneManager.LoadScene(namaSceneGame);
    }
}