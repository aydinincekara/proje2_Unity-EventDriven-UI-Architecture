using System;
using UnityEngine;

public static class EventManager
{
    // Bu bizim sinyalimiz (Event). Diðer sýnýflar bu sinyale abone olacak (Subscribe).
    public static event Action OnGameStart;

    // Bu fonksiyon sinyali ateþlemek (Trigger) için kullanýlacak.
    public static void TriggerGameStart()
    {
        // Eðer bu sinyali dinleyen (abone olan) biri varsa çalýþtýr.
        if (OnGameStart != null)
        {
            OnGameStart.Invoke();
        }
    }
}