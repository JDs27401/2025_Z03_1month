using System;
using UnityEngine;

namespace Collectibles
{
    [CreateAssetMenu(fileName = "DiamondConfig", menuName = "ScriptableObjects/DiamondConfig")]
    public class DiamondConfig : ScriptableObject
    {
        public String Name; 
        [TextArea] public String Description;
        public Sprite UISprite;
        public int pointsAmount = 500;
    }
}