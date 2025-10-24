using MStar.Pooling;
using System.Collections;
using UnityEngine;

namespace MStar.Projectiles
{
    public class ProjectileController : MonoBehaviour
    {
        [Header("Parameters")]
        public float speed;
        [Tooltip("Can be multiplied with when fired.")]
        public float baseDamage;
        [Tooltip("Time between impact and pooling. (for the effects to play out.")]
        public float poolDelay = 1f;

        internal void SetupProjectile()
        {
            throw new System.NotImplementedException();
        }

        [Tooltip("Time till repool, when nothing is hit.")]
        public float maxLifeTime = 10f;
        public bool playAudioOnImpact;

        [Header("References")]
        [Space(10)]
        public GameObject meshObject;
        public GameObject effectsObject;
        public AudioSource impactAudio;

        [HideInInspector]
        public eProjectileMovementTypes projectileMovementType;
        public bool isFired { get; private set; }

        [Header("Hit Settings")]
        [SerializeField]
        private bool m_ignoreAttacker = true;
        [SerializeField]
        private LayerMask m_hitLayerMask;
        [SerializeField]
        private TagMask m_ignoreTags;

        private bool targetHit;
        private float damageMultiplier = 1, originalPitch;
        private Transform currentTargetTF, currentAttackerTF;

        private Transform myTransform;
        private GameObject myObject;
        private Rigidbody myRigidBody;
        private Collider myCollider;
        private Coroutine homingMovementCor, lifeTimerCor;
        private bool homingCorRunning, lifeTimerRunning;

        protected virtual void Awake()
        {
            myTransform = transform;
            myObject = gameObject;
            myRigidBody = GetComponent<Rigidbody>();
            myCollider = GetComponent<Collider>();

            if (impactAudio)
                originalPitch = impactAudio.pitch;

            if (effectsObject)
                effectsObject.SetActive(false);

            if (!playAudioOnImpact && impactAudio)
                impactAudio.gameObject.SetActive(false);

            myObject.SetActive(false);
        }

        //fire forward
        public void InitiateProjectile(Transform _attacker)
        {
            currentAttackerTF = _attacker;
            damageMultiplier = 1;

            FireProjectile();
        }

        //fire forward with custom damage amount
        public void InitiateProjectile(Transform _attacker, float _damageMultiplier)
        {
            currentAttackerTF = _attacker;
            damageMultiplier = _damageMultiplier;

            FireProjectile();
        }

        //fire with target
        public void InitiateProjectile(Transform _attacker, Transform _target)
        {
            currentAttackerTF = _attacker;
            damageMultiplier = 1;
            currentTargetTF = _target;

            FireProjectile();
        }

        //fire with target and custom damage amount
        public void InitiateProjectile(Transform _attacker, Transform _target, float _damageMultiplier)
        {
            currentAttackerTF = _attacker;
            damageMultiplier = _damageMultiplier;
            currentTargetTF = _target;

            FireProjectile();
        }


        //start projectile movement
        protected virtual void FireProjectile()
        {
            // 발사 전 초기화
            ResetProjectile();

            isFired = true;
            targetHit = false;

            myObject.SetActive(true);

            if (projectileMovementType == eProjectileMovementTypes.FORWARD)
            {
                myRigidBody.linearVelocity = myTransform.forward * speed;
            }
            else if (projectileMovementType == eProjectileMovementTypes.HOMING)
            {
                if (!homingCorRunning)
                    homingMovementCor = StartCoroutine(HomingMovement());
            }
            else if (projectileMovementType == eProjectileMovementTypes.AIMED)
            {
                Vector3 dir = (currentTargetTF.position - myTransform.position).normalized;
                myTransform.forward = dir;
                myRigidBody.linearVelocity = dir * speed;
            }

            if (!lifeTimerRunning)
                lifeTimerCor = StartCoroutine(LifeTimer());

            myCollider.enabled = true;
            meshObject.SetActive(true);
        }

        // 매 발사 전 호출되는 리셋 메서드
        private void ResetProjectile()
        {
            // 코루틴 정리
            if (homingCorRunning && homingMovementCor != null)
            {
                StopCoroutine(homingMovementCor);
                homingCorRunning = false;
            }

            if (lifeTimerRunning && lifeTimerCor != null)
            {
                StopCoroutine(lifeTimerCor);
                lifeTimerRunning = false;
            }

            // Rigidbody 초기화
            //myRigidBody.linearVelocity = Vector3.zero;
            //myRigidBody.angularVelocity = Vector3.zero;

            // 상태 초기화
            targetHit = false;
            isFired = false;

            //myObject.SetActive(false);
        }

        private IEnumerator HomingMovement()
        {
            homingCorRunning = true;

            bool targetValid = true;
            GameObject targetObj = currentTargetTF.gameObject;

            while (!targetHit && targetValid)
            {
                //Check if the target has been Disabled or Destroyed.
                if (currentTargetTF == null || targetObj.activeInHierarchy == false)
                {
                    myRigidBody.linearVelocity = myTransform.forward * speed;

                    targetValid = false;
                }
                else
                {
                    Vector3 moveDirection = (currentTargetTF.position - myTransform.position).normalized;
                    myRigidBody.linearVelocity = moveDirection * speed;
                    myTransform.LookAt(currentTargetTF);
                }

                yield return null;
            }

            homingCorRunning = false;
        }

        //when nothing is hit for to long, pool the projectile.
        private IEnumerator LifeTimer()
        {
            lifeTimerRunning = true;

            yield return new WaitForSeconds(maxLifeTime);

            lifeTimerRunning = false;

            if (projectileMovementType == eProjectileMovementTypes.HOMING)
            {
                if (homingCorRunning)
                {
                    StopCoroutine(homingMovementCor);
                    homingCorRunning = false;
                }
            }

            if (!targetHit)
            {
                myRigidBody.linearVelocity = Vector3.zero;

                myCollider.enabled = false;
                meshObject.SetActive(false);

                Pool();
            }
        }
       
        private void OnTriggerEnter(Collider other)
        {
            if (targetHit)
                return;

            if (!IsValidCollision(other.gameObject))
                return;

            // 발사자와의 충돌 무시 (옵션)
            if (m_ignoreAttacker && currentAttackerTF != null)
            {
                if (other.transform == currentAttackerTF)
                    return;
            }

            targetHit = true;

            if (projectileMovementType == eProjectileMovementTypes.HOMING)
            {
                if (homingCorRunning)
                {
                    StopCoroutine(homingMovementCor);
                    homingCorRunning = false;
                }
            }

            if (lifeTimerRunning)
            {
                StopCoroutine(lifeTimerCor);
                lifeTimerRunning = false;
            }

            myRigidBody.linearVelocity = Vector3.zero;

            myCollider.enabled = false;
            meshObject.SetActive(false);

            if (playAudioOnImpact && impactAudio)
                impactAudio.pitch = originalPitch + Random.Range(-0.1f, 0.1f);

            if(effectsObject)
                effectsObject.SetActive(true);

            //call the IProjectileDamageable interface on the target we hit, if it has IProjectileDamageable implemented.
            other.transform.GetComponent<IProjectileDamageable>()?.OnProjectileDamage(currentAttackerTF, baseDamage * damageMultiplier);

            Invoke("Pool", poolDelay);//delayed so the effects can play out.
        }

        private void Pool()
        {
            if(effectsObject)
                effectsObject.SetActive(false);
            myObject.SetActive(false);

            isFired = false;

            // 풀로 반환
            LocalObjectPool.Release(this);
        }

        private bool IsValidCollision(GameObject obj)
        {
            int objLayer = obj.layer;
            int layerMask = 1 << objLayer;

            // collisionLayers에 포함된 레이어만 충돌
            if ((m_hitLayerMask.value & layerMask) == 0)
                return false;

            // ignoreTags 체크
            if (m_ignoreTags.value != 0 && m_ignoreTags.HasTag(obj))
                return false;

            // collisionTags 체크 (Nothing(0)이면 모든 태그 허용)
            //if (collisionTags.value != 0 && !collisionTags.HasTag(obj))
            //    return false;

            return true;
        }
    }
}
