using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Button startButton;
    public GameObject mainMenuPanel; // Butona basýldýðýnda kapanacak olan menü

    void Start()
    {
        // Butona týklandýðýnda StartGameClicked fonksiyonunu çalýþtýr
        startButton.onClick.AddListener(StartGameClicked);
    }

    void StartGameClicked()
    {
        Debug.Log("UI: Butona basýldý! Sinyal gönderiliyor...");

        // 1. EventManager'a gidip oyunu baþlatma sinyalini ateþliyoruz
        EventManager.TriggerGameStart();

        // 2. Kendi iþimizi (Menüyü kapatma) yapýp aradan çekiliyoruz
        mainMenuPanel.SetActive(false);
    }
}