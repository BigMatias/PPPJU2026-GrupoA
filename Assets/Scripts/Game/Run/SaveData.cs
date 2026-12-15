using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int chico;
    public int mesa;
    public int handsPlayedThisMesa;
    public int handsPlayedThisRun;
    public float mesaScore;
    public int money;
    public bool inShop;
    public List<string> deck = new();
    public List<string> boughtCards = new();
    public List<int> drawPile = new();
    public List<GauchoSave> gauchos = new();
    public List<string> shopGauchos = new();
    public List<string> shopCards = new();

    [Serializable]
    public class GauchoSave
    {
        public string id;
        public int stack;
    }
}
