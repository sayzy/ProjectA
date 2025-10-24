using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Weapon
{
    public class WeaponFireEffect : WeaponComponent
    {
        [SerializeField]
        private ParticleSystem fireParticles;

        public override void Fire()
        {
            PlayFireParticlel();
        }

        private void PlayFireParticlel()
        {
            fireParticles.Play();
        }
    }
}
