using MStar.Pooling;
using UnityEngine;

namespace MStar.Projectiles
{
    public enum eProjectileMovementTypes { FORWARD, HOMING, AIMED }

    public class ProjectileManager : MonoBehaviour
    {
        public static ProjectileManager _Instance;

        private void Awake()
        {
            if (_Instance == null)
                _Instance = this;
            else Destroy(this);
        }

        #region FireProjectileForward
        //fire forward with projectile name and startpoint
        public void FireProjectileForward(GameObject projectilePrefab, Transform _startPointTF)
        {
            Debug.Log("FireProjectileForward");
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(null);
            }
        }

        //fire forward with projectile name and startpoint and custom damage to apply
        public void FireProjectileForward(GameObject projectilePrefab, Transform _startPointTF, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(null, _damageMultiplier);
            }
        }

        //fire forward with projectile name and startpoint
        public void FireProjectileForward(GameObject projectilePrefab, Transform _startPointTF, Transform _attacker)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(_attacker);
            }
        }

        //fire forward with projectile name and startpoint and custom damage to apply
        public void FireProjectileForward(GameObject projectilePrefab, Transform _startPointTF, Transform _attacker, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(_attacker, _damageMultiplier);
            }
        }
        #endregion FireProjectileForward

        #region FireProjectileAimed
        //fire aimend with projectile name, startpoint and target 
        public void FireProjectileAimed(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.AIMED;
                spawnedProjectile.InitiateProjectile(null, _targetTF);
            }
        }

        //fire aimed with projectile name, startpoint, target and custom damage to apply
        public void FireProjectileAimed(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.AIMED;
                spawnedProjectile.InitiateProjectile(null, _targetTF, _damageMultiplier);
            }
        }

        //fire aimend with projectile name, startpoint and target 
        public void FireProjectileAimed(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF, Transform _attacker)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.AIMED;
                spawnedProjectile.InitiateProjectile(_attacker, _targetTF);
            }
        }

        //fire aimed with projectile name, startpoint, target and custom damage to apply
        public void FireProjectileAimed(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF, Transform _attacker, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.AIMED;
                spawnedProjectile.InitiateProjectile(_attacker, _targetTF, _damageMultiplier);
            }
        }
        #endregion FireProjectileAimed

        #region FireProjectileHoming
        //fire homing with projectile name, startpoint, and target
        public void FireProjectileHoming(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.HOMING;
                spawnedProjectile.InitiateProjectile(null, _targetTF);
            }
        }

        //fire homing with projectile name, startpoint, target and custom damage to apply
        public void FireProjectileHoming(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.HOMING;
                spawnedProjectile.InitiateProjectile(null, _targetTF, _damageMultiplier);
            }
        }

        //fire homing with projectile name, startpoint, and target
        public void FireProjectileHoming(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF, Transform _attacker)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.HOMING;
                spawnedProjectile.InitiateProjectile(_attacker, _targetTF);
            }
        }

        //fire homing with projectile name, startpoint, target and custom damage to apply
        public void FireProjectileHoming(GameObject projectilePrefab, Transform _startPointTF, Transform _targetTF, Transform _attacker, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.rotation = _startPointTF.rotation;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.HOMING;
                spawnedProjectile.InitiateProjectile(_attacker, _targetTF, _damageMultiplier);
            }
        }
        #endregion FireProjectileHoming

        #region FireProjectileDirectional
        //fire in a direction with projectile name and startpoint
        public void FireProjectileDirectional(GameObject projectilePrefab, Transform _startPointTF, Vector3 _moveDirection)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.forward = _moveDirection;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(null);
            }
        }

        //fire in a direction with projectile name and startpoint and custom damage to apply
        public void FireProjectileDirectional(GameObject projectilePrefab, Transform _startPointTF, Vector3 _moveDirection, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.forward = _moveDirection;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(null, _damageMultiplier);
            }
        }

        //with reference to the attacker passed to the target
        //fire in a direction with projectile name and startpoint
        public void FireProjectileDirectional(GameObject projectilePrefab, Transform _startPointTF, Vector3 _moveDirection, Transform _attacker)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.forward = _moveDirection;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(_attacker);
            }
        }

        //fire in a direction with projectile name and startpoint and custom damage to apply
        public void FireProjectileDirectional(GameObject projectilePrefab, Transform _startPointTF, Vector3 _moveDirection, Transform _attacker, float _damageMultiplier)
        {
            ProjectileController pooledProjectileController = projectilePrefab.GetComponent<ProjectileController>();
            ProjectileController spawnedProjectile = LocalObjectPool.Acquire(pooledProjectileController);

            if (spawnedProjectile != null)
            {
                //fire the projectile
                spawnedProjectile.transform.position = _startPointTF.position;
                spawnedProjectile.transform.forward = _moveDirection;

                spawnedProjectile.projectileMovementType = eProjectileMovementTypes.FORWARD;
                spawnedProjectile.InitiateProjectile(_attacker, _damageMultiplier);
            }
        }
        #endregion FireProjectileDirectional

        // destroy all projectiles and clear all poolLists
        public void ClearAllPools()
        {
            LocalObjectPool.Clear();
        }
    }
}
