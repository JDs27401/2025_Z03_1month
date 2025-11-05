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

        void Awake()
        {
            
        }
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        public void DealDamage(int damage)
        {
            health -= damage;
        }
    }    
}
