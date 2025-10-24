using MStar.Pooling;
using System.Collections;
using UnityEngine;

namespace MStar.Projectiles
{
    public class ArrowController : ProjectileController
    {
        [Header("Bow References")]
        [Space(10)]
        public GameObject trailObject;
        public GameObject shadowObject;

        protected override void Awake()
        {
            base.Awake();
            if (trailObject) trailObject.SetActive(false);
            if (shadowObject) shadowObject.SetActive(false);
        }

        protected override void FireProjectile()
        {
            base.FireProjectile();
            if (trailObject) trailObject.SetActive(true);
            if (shadowObject) shadowObject.SetActive(true);
        }
    }
}
