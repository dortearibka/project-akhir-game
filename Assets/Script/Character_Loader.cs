using UnityEngine;

public class CharacterLoader : MonoBehaviour
{
    [Header("Referensi Objek")]
    public GameObject player1; 
    public GameObject player2; 

    [Header("Aset Karakter")]
    public Sprite spriteSanta;
    public Sprite spriteGinger;
    public RuntimeAnimatorController animSanta;  
    public RuntimeAnimatorController animGinger; 

    // --- UKURAN TARGET (SESUAI REQUEST) ---
    private float sizeSanta = 0.4f;  // Ukuran Santa
    private float sizeGinger = 1.5f; // Ukuran Ginger

    void Start()
    {
        // Jaga-jaga jika game ter-pause dari menu
        Time.timeScale = 1f;

        // Setup Player 1 & 2
        SetupCharacter(player1, GameData.p1PakaiSanta);
        SetupCharacter(player2, GameData.p2PakaiSanta);
    }

    void SetupCharacter(GameObject player, bool isSanta)
    {
        SpriteRenderer rend = player.GetComponent<SpriteRenderer>();
        Animator anim = player.GetComponent<Animator>();

        // 1. CEK ARAH DARI INSPECTOR (ANTI-MOONWALK)
        // Kita ambil tanda positif/negatif dari scale yang kamu set di scene
        // Kalau kamu set -1 (kiri), dia akan simpan nilai -1.
        float arahHadap = Mathf.Sign(player.transform.localScale.x);

        if (isSanta)
        {
            rend.sprite = spriteSanta;
            anim.runtimeAnimatorController = animSanta;
            player.name = "Santa";
            
            // Rumus: 0.4 dikali Arah (+/-)
            // Hasil: Ukuran jadi 0.4, arah tetap mengikuti inspector
            player.transform.localScale = new Vector3(sizeSanta * arahHadap, sizeSanta, 1f);
        }
        else
        {
            rend.sprite = spriteGinger;
            anim.runtimeAnimatorController = animGinger;
            player.name = "Gingerbread";

            // Rumus: 1.5 dikali Arah (+/-)
            // Hasil: Ukuran jadi 1.5, arah tetap mengikuti inspector
            player.transform.localScale = new Vector3(sizeGinger * arahHadap, sizeGinger, 1f);
        }

        // 2. FIX ANIMASI MACET (RESET TOTAL)
        anim.Rebind(); 
        anim.Update(0f);
        
        // Hapus semua parameter bool sisa
        foreach(AnimatorControllerParameter param in anim.parameters) {
            if(param.type == AnimatorControllerParameterType.Bool) {
                anim.SetBool(param.name, false);
            }
        }

        // Paksa animasi Idle jalan di frame pertama
        if (isSanta) anim.Play("santa_idle", 0, 0f);
        else anim.Play("ginger_idle", 0, 0f);
    }
}