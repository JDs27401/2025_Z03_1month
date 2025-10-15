using System;
using UnityEngine;



namespace Collectibles
{
    [CreateAssetMenu(fileName = "KeyConfig", menuName = "ScriptableObjects/KeyConfig")]
    public class KeyConfig : ScriptableObject
    {
        public String Name; 
        [TextArea] public String Description;
        public Sprite UISprite;
    }
}