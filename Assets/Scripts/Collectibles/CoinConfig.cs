using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CoinConfig", menuName = "ScriptableObjects/CoinConfig")]

public class CoinConfig : ScriptableObject
{
    public String Name; 
    [TextArea] public String Description;
    public Sprite UISprite;
    public int pointsAmount = 100;

}
