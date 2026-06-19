using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Obje sahnede aktifleþtiðinde sinyale (event) ABONE OLUR
    private void OnEnable()
    {
        EventManager.OnGameStart += PlayStartSound;
    }

    // Obje silindiðinde veya kapandýðýnda ABONELÝKTEN ÇIKAR (Çok önemlidir!)
    private void OnDisable()
    {
        EventManager.OnGameStart -= PlayStartSound;
    }

    // Sinyal geldiðinde çalýþacak olan asýl görev
    private void PlayStartSound()
    {
        Debug.Log("SES YÖNETÝCÝSÝ: Sinyal alýndý! Arka plan müziði ve efektler çalýnýyor...");
        // Ýleride buraya gerçek bir AudioSource çalma kodu eklenebilir.
    }
}