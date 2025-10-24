using UnityEngine;

namespace Weapon
{
	public abstract class WeaponComponent : MonoBehaviour
	{
		// PUBLIC MEMBERS

		//public byte WeaponActionId { get; set; }
		public RangedWeapon Weapon { get; set; }
		public Transform FireTransform { get; set; }

		public virtual bool IsBusy => false;

		// PUBLIC METHODS

		public virtual bool CanFire() => true;

		// 조준
		public virtual void Aim() { }

		// 발사
		public virtual void Fire() { }
		//public virtual void FireRender() { }
	}
}