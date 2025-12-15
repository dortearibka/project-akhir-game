using UnityEngine;

public class SimpleFollow : MonoBehaviour
{
    public Transform targetYangDiikuti;
    public Vector3 offset = new Vector3(0, 1, -10); // Jarak kamera standar
    public float kecepatan = 5f; // Kecepatan mengikuti

    void LateUpdate()
    {
        if (targetYangDiikuti == null) return;

        // Tentukan posisi tujuan (Posisi player + jarak offset)
        Vector3 tujuan = targetYangDiikuti.position + offset;
        
        // Kita kunci Z di -10 agar tidak zoom in/out aneh
        tujuan.z = offset.z; 

        // Gerakkan kamera dengan mulus ke posisi tujuan
        transform.position = Vector3.Lerp(transform.position, tujuan, kecepatan * Time.deltaTime);
    }
}