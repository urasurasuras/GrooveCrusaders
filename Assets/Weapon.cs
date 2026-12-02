using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField]
    Vector3 dirDiff;
    GameObject owner;
    GameObject crosshair;

    public float rotationDZ;

    [SerializeField] float attackDamage = 1f;
    [SerializeField] float attackRange = 6f; // world units from weapon to target
    Crosshair aim;
    // Start is called before the first frame update
    void Start()
    {
        owner = transform.parent.gameObject;
        crosshair = owner.transform.GetChild(0).gameObject;
        aim = crosshair.GetComponent<Crosshair>();
    }

    // Update is called once per frame
    void Update()
    {
        var diff = owner.transform.position - crosshair.transform.position;
        dirDiff = diff;
        if ((diff.magnitude > rotationDZ)) {
            diff.Normalize();

            transform.rotation = Quaternion.Euler(
            -20,
            0,
            Mathf.Atan2(
                diff.y,
                diff.x
                ) * Mathf.Rad2Deg - 180
            );

        }
    }
    public void Attack()
    {
        Targetable target = aim ? aim.CurrentTarget : null;
        if (!target) return;

        float sqrRange = ((Vector2)target.transform.position - (Vector2)owner.transform.position).sqrMagnitude;
        if (sqrRange > attackRange * attackRange) return;

        if (target.TryGetComponent(out Health health)) health.TakeDamage(attackDamage);
    }
    #region
    private void OnDrawGizmos()
    {
        //Gizmos.DrawLine(owner.transform.position, crosshair.transform.position);
    }
    #endregion
}
