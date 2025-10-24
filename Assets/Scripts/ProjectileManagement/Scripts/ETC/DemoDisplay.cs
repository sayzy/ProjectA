using UnityEngine;
using MStar.Projectiles;

public class DemoDisplay : MonoBehaviour
{
    [SerializeField]
    private Transform camBaseTF, followTF;
    private bool chakeCam = true;

    // Start is called before the first frame update
    void Start()
    {
        ProjectileController[] projContrlrs = GetComponentsInChildren<ProjectileController>();

        for (int i = 0; i < projContrlrs.Length; i++)
        {
            projContrlrs[i].SetupProjectile();
            projContrlrs[i].projectileMovementType = eProjectileMovementTypes.FORWARD;
            projContrlrs[i].InitiateProjectile(null);
        }
    }
    private void Update()
    {
        if (chakeCam)
            camBaseTF.position = followTF.position + (Random.insideUnitSphere * 0.02f);
    }

    public void OnImpact()
    {
        chakeCam = false;
    }
}
