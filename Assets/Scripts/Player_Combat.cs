// using UnityEngine;

// public class Player_Combat : MonoBehaviour
// {
//     public Transform attackPoint;

//     public LayerMask enemyLayer;
//     public StatsUI statsUI;

//     public Animator anim;
//     public float cooldown = 2f;
//     private float timer;
 
//     private void Update()
//     {
//         if (timer > 0)
//         {
//             timer -= Time.deltaTime;
//         }
//     }
//     public void Attack()
//     {
//         if (timer <= 0)
//         {
//             anim.SetBool("isAttacking", true);




//             timer = cooldown;
//         }
//     }
//     public void DealDamage()
//     {
//         StatsManager.Instance.damage += 1;
//         statsUI.UpdateDamage();
//         Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.Instance.weaponRange, enemyLayer);
//         if (enemies.Length > 0)
//         {
//             enemies[0].GetComponent<Enemy_Health>().ChangeHealth(-StatsManager.Instance.damage);
//             enemies[0].GetComponent<Enemy_Knockback>().Knockback(transform, StatsManager.Instance.knockbackForce, StatsManager.Instance.knockbackTime,StatsManager.Instance.stunTime);
//         }
//     }

//     public void FinishAttacking()
//     {
//         anim.SetBool("isAttacking", false);
//     }
    
//     private void OnDrawGizmosSelected()
//     {
//        Gizmos.color = Color.red;
//        Gizmos.DrawWireSphere(attackPoint.position, StatsManager.Instance.weaponRange);
//     }
// }
using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public StatsUI statsUI;
    public Animator anim;

    public float cooldown = 2f;
    private float timer;

    private TrailRenderer trail;
    private bool isAttacking;

    private void Start()
    {
        // ---- Blue Energy Trail ----
        GameObject trailObj = new GameObject("BlueSlashTrail");
        trailObj.transform.SetParent(attackPoint);
        trailObj.transform.localPosition = Vector3.zero;
        trailObj.transform.localRotation = Quaternion.identity;

        trail = trailObj.AddComponent<TrailRenderer>();

        // Make the trail last longer and stretch wider
        trail.time = 0.45f;            // stays visible longer (was 0.25)
        trail.startWidth = 0.35f;      // thicker start (looks like a big sword arc)
        trail.endWidth = 0.05f;        // slight taper
        trail.minVertexDistance = 0.005f;
        trail.alignment = LineAlignment.TransformZ; // stay flat in 2D

        // Create a glowing blue gradient with a longer fade
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0.0f),
                new GradientColorKey(new Color(0.2f, 0.6f, 1f), 0.2f),
                new GradientColorKey(new Color(0.1f, 0.2f, 0.6f), 0.7f),
                new GradientColorKey(Color.clear, 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.9f, 0.2f),
                new GradientAlphaKey(0.4f, 0.8f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        trail.colorGradient = gradient;

        // Stronger glow (URP-safe)
        trail.material = new Material(Shader.Find("Sprites/Default"));
        trail.material.color = new Color(0.3f, 0.7f, 1.2f, 1f);

        trail.emitting = false;
    }

    private void Update()
    {
        if (timer > 0)
            timer -= Time.deltaTime;
    }

    public void Attack()
    {
        if (timer <= 0)
        {
            anim.SetBool("isAttacking", true);
            isAttacking = true;

            if (trail != null)
                trail.emitting = true;

            // Spark burst at attack start
            CreateSparkBurst(attackPoint.position);

            timer = cooldown;
            Invoke(nameof(StopTrail), 0.45f); // match longer trail time
        }
    }

    public void DealDamage()
    {
        StatsManager.Instance.damage += 1;
        statsUI.UpdateDamage();

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            StatsManager.Instance.weaponRange,
            enemyLayer
        );

        if (enemies.Length > 0)
        {
            enemies[0].GetComponent<Enemy_Health>().ChangeHealth(-StatsManager.Instance.damage);
            enemies[0].GetComponent<Enemy_Knockback>().Knockback(
                transform,
                StatsManager.Instance.knockbackForce,
                StatsManager.Instance.knockbackTime,
                StatsManager.Instance.stunTime
            );

            // Burst on hit
            CreateSparkBurst(enemies[0].transform.position);
        }
    }

    private void StopTrail()
    {
        if (trail != null)
            trail.emitting = false;

        FinishAttacking();
    }

    public void FinishAttacking()
    {
        anim.SetBool("isAttacking", false);
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, StatsManager.Instance.weaponRange);
    }

    // ---- Spark Burst Effect ----
    private void CreateSparkBurst(Vector3 position)
    {
        GameObject sparkObj = new GameObject("SparkBurst");
        ParticleSystem ps = sparkObj.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.3f;
        main.startLifetime = 0.25f;
        main.startSpeed = 9f;
        main.startSize = 0.12f;
        main.startColor = new Color(0.5f, 0.8f, 1f, 1f);
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0.0f, 20) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.12f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(0.6f, 0.9f, 1f), 0.0f),
                new GradientColorKey(Color.clear, 1.0f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = grad;

        sparkObj.transform.position = position;
        ps.Play();

        Destroy(sparkObj, main.duration + main.startLifetime.constantMax);
    }
}
