using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "ScriptableObjects/PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        public int health = 500;
        public int points;
        public int healthPotionPossessed;
        public bool possessesKey;
        public int collectedCoins;
        public float gravityScale = 4;
        public bool hasSword;
        public bool Level1Finished = false;
        public bool Level2Finished = false;
        public bool Level3Finished = false;

        public void DealDamage(int damage)
        {
            health -= damage;
        }
    }
}
