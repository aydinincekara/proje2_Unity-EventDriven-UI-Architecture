using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI statusText;

    private void OnEnable()
    {
        EventManager.OnGameStart += StartGameProcess;
    }

    private void OnDisable()
    {
        EventManager.OnGameStart -= StartGameProcess;
    }

    private void StartGameProcess()
    {
        Debug.Log("OYUN YÖNETÝCÝSÝ: Sinyal alýndý! Karakterler sahneye yerleþtiriliyor...");

        // Ekranda oluþturduðumuz o durum metnini güncelliyoruz
        if (statusText != null)
        {
            statusText.text = "Sistem: Oyun Baþarýyla Baþladý!";
        }
    }
}