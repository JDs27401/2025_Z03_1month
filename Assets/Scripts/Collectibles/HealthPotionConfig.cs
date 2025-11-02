using System;
using UnityEngine;

namespace Collectibles
{
    [CreateAssetMenu(fileName = "HealthPotionConfig", menuName = "ScriptableObjects/HealthPotionConfig")]
    public class HealthPotionConfig : ScriptableObject
    {
        public String name;
        [TextArea] public String description;
        public Sprite UISprite;
        public int healAmount = 250;
    }
}