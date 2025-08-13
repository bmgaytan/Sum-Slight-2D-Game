using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    public UnityEvent<int, Vector2> damageableHit;
    public UnityEvent damageableDeath;
    public UnityEvent<int, int> healthChanged;

    public GameObject deathScreen;

    Animator animator;  
    [SerializeField]
    private int _maxHealth = 100;
    public int MaxHealth
    {
        get
        {
            return _maxHealth;
        }
        set 
        {
            _maxHealth = value;
        }
    }

    [SerializeField]
    private int _health = 100;
    public int Health
    {
        get
        {
            return _health;
        }
        set
        {
            _health = value;
            healthChanged?.Invoke(_health, MaxHealth);

            // Check for death only if it's alive
            if (_health <= 0 && IsAlive)
            {
                IsAlive = false; // This will invoke damageableDeath
            }
        }
    }
        
    [SerializeField]
    private bool _isAlive = true;
    [SerializeField]
    private bool isInvincible = false;
    private float timeSinceHit = 0;
    public float invincibilityTime = 0.25f;
    
    
    
    public bool IsAlive { 
        get
        {
            return _isAlive;
        } 
        
        set
        {
            _isAlive = value;
            animator.SetBool(AnimationStrings.isAlive, value);
            Debug.Log("IsAlive: " + value);

    if(value == false)
    {
        damageableDeath.Invoke();
        deathScreen.SetActive(true);

    }

        } 
    }

    
    public bool LockVelocity { get {
        return animator.GetBool(AnimationStrings.lockVelocity);
    } 
    set 
        {
            animator.SetBool(AnimationStrings.lockVelocity, value);
        }
    }
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
        Health = MaxHealth; // Initialize health to max when the object is created
    }

    private void Update()
    {
        if(isInvincible)
        {
            if(timeSinceHit > invincibilityTime)
            {
                isInvincible = false;
                timeSinceHit = 0;
            }
            timeSinceHit += Time.deltaTime;
        }
        
    }
    public bool Hit(int damage, Vector2 knockback)
    {
        // Prevent hitting when not alive
        if(!IsAlive) return false;

        if(!isInvincible)
        {
            Health -= damage;
            isInvincible = true;

            animator.SetTrigger(AnimationStrings.hitTrigger);
            LockVelocity = true;
            damageableHit?.Invoke(damage, knockback);
            CharacterEvents.characterDamaged.Invoke(gameObject, damage);

            return true;
        }
        return false;
    }

    public bool Heal(int healthRestore)
    {
        if(IsAlive && Health < MaxHealth)
        {
            int maxHeal = Mathf.Max(MaxHealth - Health, 0);
            int actualHeal = Mathf.Min(maxHeal, healthRestore);
            Health += actualHeal;
            CharacterEvents.characterHealed(gameObject, actualHeal);
            return true;
        }
        return false;
    }

    
}
