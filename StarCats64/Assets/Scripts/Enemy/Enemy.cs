using System;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public StateMachine stateMachine { get; private set; }
    public SpriteRenderer spriteRenderer { get; private set; }
    
    public Transform target;

    public float moveSpeed = 0.2f;

    [SerializeField] private float fireRate = 1f;
        
    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        stateMachine = gameObject.AddComponent<StateMachine>();
        stateMachine.ChangeState(new IdleState(this));
    }

    private void Update()
    {
        stateMachine.Update();
    }

    public bool CanSeeTarget() => DistanceToTarget() < 10f;
    public float DistanceToTarget() => target ? Vector3.Distance(transform.position, target.position) : Mathf.Infinity;

    public void Shoot()
    {
        if (bulletPrefab && firePoint)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }

    public void DealDamage()
    {
        
    }
}