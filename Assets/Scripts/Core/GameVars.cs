using System;
using System.Collections.Generic;
using UnityEngine;

// Variabili/flag globali del gioco, per nome. Un flag è un intero: 0 = falso, diverso da 0 = vero.
// Esempio: GameVars.SetFlag("ha_chiave");  if (GameVars.Flag("ha_chiave")) ...
public static class GameVars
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

    public static void Aggiungi(string nome, int quantita = 1) => Set(nome, Get(nome) + quantita);

    public static bool Flag(string nome) => Get(nome) != 0;

    public static void SetFlag(string nome, bool valore = true) => Set(nome, valore ? 1 : 0);

    // Azzera tutto (anche a ogni avvio del Play, così non restano valori vecchi).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => valori.Clear();
}
