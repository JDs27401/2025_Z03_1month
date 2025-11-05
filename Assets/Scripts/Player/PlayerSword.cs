using System.Numerics;
using Collectibles;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

namespace Player
{
    public class PlayerSword : MonoBehaviour
    {
        [SerializeField] private GameObject swordInHand;
        [SerializeField] private Transform handPoint; //rightHand
        [SerializeField] private Transform handPoint2; //leftHand;
        [SerializeField] private SpriteRenderer playerSprite;
        [SerializeField] private PlayerConfig playerConfig;

        [SerializeField] private Transform attackOrigin;
        [SerializeField] private float attackRadius = 0.65f;

        private float cooldownTime = 0.5f;
        private float cooldownTimer = 0f;

        private Animator animator;
        [SerializeField] private string attackAnimationName = "sword_attack";
        
        private GameObject currentSword;

        void Update()
        {

            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
                return;
            }

            if (Input.GetKey(KeyCode.K) && playerConfig.hasSword)
            {
                if (animator != null)
                    animator.SetTrigger("Attack");
                
                Attack();
                
                cooldownTimer = cooldownTime;
            }

            swapSwordBetweenHands();
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireSphere(handPoint.position, attackRadius);
            Gizmos.DrawWireSphere(handPoint2.position, attackRadius);
        }

        public void EquipSword()
        {
            if (currentSword != null) 
                return;
            currentSword = Instantiate(swordInHand, handPoint);
            currentSword.transform.localPosition = Vector3.zero;
            currentSword.transform.localScale = Vector3.one;
            animator = currentSword.GetComponent<Animator>();
        }

        private void Attack()
        {
            Transform targetHand = playerSprite.flipX ? handPoint2 : handPoint;
                    
            Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(targetHand.position, attackRadius);
            
            foreach (var enemy in enemiesInRange) 
            { 
                if (enemy.CompareTag("Enemy")) 
                { 
                    Destroy(enemy.transform.parent.gameObject);
                }
            }
        }

        private void swapSwordBetweenHands()
        {
            if (currentSword == null) return;
            Transform targetHand = playerSprite.flipX ? handPoint2 : handPoint;

            if (currentSword.transform.parent != targetHand)
            {
                currentSword.transform.SetParent(targetHand);
                currentSword.transform.localPosition = Vector3.zero;
                currentSword.transform.localScale = Vector3.one;
            }
            var swordSprite = currentSword.GetComponent<SpriteRenderer>();
            if (swordSprite != null)
                if (playerSprite.flipX)
                {
                    swordSprite.transform.localEulerAngles = new Vector3(0f, 0f, 135f);
                    swordSprite.flipY = true;
                }
                else
                {
                    swordSprite.transform.localEulerAngles = new Vector3(0f, 0f, 45f);
                    swordSprite.flipY = false;
                }
        }
    }
}