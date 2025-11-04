using System.Numerics;
using Collectibles;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Vector3 = UnityEngine.Vector3;

namespace Player
{
    public class PlayerSword : MonoBehaviour
    {
        [SerializeField] private GameObject swordInHand;
        [SerializeField] private Transform handPoint;
        [SerializeField] private SpriteRenderer playerSprite;

        [SerializeField] private Transform attackOrigin;
        [SerializeField] private float attackRadius = 0.65f;
        
        private GameObject currentSword;

        void Update()
        {
            
            if (Input.GetKey(KeyCode.K))
            {
                
                Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(handPoint.position, attackRadius);
                Debug.Log("K");
                foreach (var enemy in enemiesInRange)
                {
                    Debug.Log("Wykryto wroga");
                    if (enemy.CompareTag("Enemy"))
                    {
                        Debug.Log("Zabito wroga");
                        Destroy(enemy.transform.parent.gameObject);
                    }
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireSphere(handPoint.position, attackRadius);
        }

        public void EquipSword()
        {
            if (currentSword != null) 
                return;
            currentSword = Instantiate(swordInHand, handPoint);
            currentSword.transform.localPosition = Vector3.zero;
            currentSword.transform.localScale = Vector3.one;
        }
    }
}