using System;
using System.Collections.Generic;
using UnityEngine;

// Variabili/flag globali del gioco, per nome (0 = falso/assente).
// Esempio: GameState.Add("coraggio", 1);  if (GameState.Get("ha_chiave") == 1) ...
public static class GameState
{
    static readonly Dictionary<string, int> valori = new Dictionary<string, int>();

    // Lanciato a ogni modifica: (nome, nuovo valore).
    public static event Action<string, int> OnCambio;

    public static int Get(string nome, int predefinito = 0) =>
        valori.TryGetValue(nome, out int v) ? v : predefinito;

    public static void Set(string nome, int valore)
    {
        valori[nome] = valore;
        OnCambio?.Invoke(nome, valore);
    }

    public static void Add(string nome, int quantita = 1) => Set(nome, Get(nome) + quantita);

    // Azzera tutto (anche a ogni avvio del Play, così non restano valori vecchi).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => valori.Clear();
}


