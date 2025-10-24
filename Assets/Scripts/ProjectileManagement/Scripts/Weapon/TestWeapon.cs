using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using MStar.Projectiles;

namespace MStar.Weapon
{
    public class TestWeapon : MonoBehaviour
    {
        [SerializeField]
        private Transform turretTF, firePointTF, targetTF, myTF;
        [SerializeField]
        private Text infoText, currentText;
        [SerializeField]
        private ParticleSystem fireParticles;

        private ProjectileManager m_projectileManager;

        private int projectileNR;

        private AudioSource fireAudio;

        [SerializeField]
        private GameObject[] m_projectilePrefabs;

        private void Start()
        {
            myTF = transform;
            fireAudio = GetComponent<AudioSource>();
            m_projectileManager = ProjectileManager._Instance;
            currentText.text = m_projectilePrefabs[projectileNR].name;
            StartCoroutine(ShowPoolsInfo());
        }

        public void ChangeProjectile()
        {
            projectileNR += 1;

            if (projectileNR >= m_projectilePrefabs.Length)
                projectileNR = 0;

            currentText.text = m_projectilePrefabs[projectileNR].name;
        }

        public void FireForward()
        {
            transform.rotation = Quaternion.identity;
            TurretRecoil();

            m_projectileManager.FireProjectileForward(m_projectilePrefabs[projectileNR], firePointTF);
        }

        public void FireHoming()
        {
            myTF.LookAt(targetTF);
            TurretRecoil();

            m_projectileManager.FireProjectileHoming(m_projectilePrefabs[projectileNR], firePointTF, targetTF);
        }

        public void FireAimed()
        {
            myTF.LookAt(targetTF);
            TurretRecoil();

            m_projectileManager.FireProjectileAimed(m_projectilePrefabs[projectileNR], firePointTF, targetTF);
        }

        public void FireDirectional()
        {
            Vector3 randDir = Random.insideUnitSphere;
            myTF.forward = randDir;
            TurretRecoil();

            m_projectileManager.FireProjectileDirectional(m_projectilePrefabs[projectileNR], firePointTF, randDir);
        }

        private IEnumerator ShowPoolsInfo()
        {
            while (true)
            {
                infoText.text = "";// m_projectileManager.GetPoolsInfo();

                yield return new WaitForSeconds(0.5f);
            }
        }

        public void EmptyAllPools()
        {
            m_projectileManager.ClearAllPools();
        }

        private void TurretRecoil()
        {
            fireParticles.Play();
            fireAudio.pitch = Random.Range(0.95f, 1.05f);
            fireAudio.Play();
            turretTF.localPosition = new Vector3(0, 0, -0.6f);
        }

        private void Update()
        {
            turretTF.localPosition = Vector3.MoveTowards(turretTF.localPosition, Vector3.zero, 6f * Time.deltaTime);
        }
    }
}
