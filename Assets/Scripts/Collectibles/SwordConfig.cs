using System;
using UnityEngine;

namespace Collectibles
{
    [CreateAssetMenu(fileName = "SwordConfig", menuName = "ScriptableObjects/SwordConfig")]
    public class SwordConfig : ScriptableObject
    {
        public String Name;
        [TextArea] public String Description;
        public Sprite UISprite;
    }
}