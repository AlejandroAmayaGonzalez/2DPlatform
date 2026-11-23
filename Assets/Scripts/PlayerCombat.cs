using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Represent the type of weapon the player is using
/// </summary>
public enum WeaponType{ None, Sword, Bow }

public class PlayerCombat : MonoBehaviour {

    [Header("Bow Settings")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private float shootCooldown = 0.5f; // Cooldown time in seconds

    [Header("Sword Settings")]
    [SerializeField] private float swordAttackRange = 0.5f;   // Radius of the sword attack area
    [SerializeField] private LayerMask enemyLayer;  // Layer that sword can hit
    [SerializeField] private float swordCooldown = 0.5f; // Cooldown time in seconds

    [Header("Animations (One controller per weapon)")]
    [SerializeField] private RuntimeAnimatorController unarmedAnimatorController;
    [SerializeField] private RuntimeAnimatorController bowAnimatorController;
    [SerializeField] private RuntimeAnimatorController swordAnimatorController;

    [Header("Starting inventory (testing)")]
    [SerializeField] private bool startWithSword = false;
    [SerializeField] private int startArrows = 0;

    Animator animator;
    Transform arrowSpawnPoint;
    Transform swordAttackPoint;

    // Raised when inventory changes (HUD listens to update the UI)
    public event Action InventoryChanged;

    // Public variables with get, set and default value
    public bool HasSword { get; private set; }
    public int Arrows { get; private set; }
    public WeaponType CurrentWeapon { get; private set; } = WeaponType.None;

    float lastShootTime = -999f; // Track the last time the player shot an arrow

    void Start(){
        int selectedCharacterIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);
        animator = transform.GetChild(0).GetChild(selectedCharacterIndex).GetComponent<Animator>();

        arrowSpawnPoint = transform.GetChild(1).GetComponent<Transform>();
        swordAttackPoint = transform.GetChild(2).GetComponent<Transform>();

        if (startWithSword){ AddSword(); }
        if (startArrows > 0){ AddArrows(startArrows); }

        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Add a specified number of arrows. 
    /// </summary>
    /// <param name="startArrows"></param>
    public void AddArrows(int startArrows){
        Arrows += startArrows;

        if (CurrentWeapon == WeaponType.None){ EquipWeapon(WeaponType.Bow); }
        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Adds a sword to player's inventory and updates the animator controller. Equip if no weapon is used
    /// </summary>
    public void AddSword(){
        HasSword = true;
        if (CurrentWeapon == WeaponType.None){ EquipWeapon(WeaponType.Sword); }

        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Equips a certain weapon
    /// </summary>
    /// <param name="weapon"></param>
    private void EquipWeapon(WeaponType weapon){
        if (weapon == CurrentWeapon) return;    // No need to equip the same weapon
        CurrentWeapon = weapon;
        UpdateAnimatorController();
        InventoryChanged?.Invoke();
    }

    private void UpdateAnimatorController(){
        RuntimeAnimatorController controller;

        switch (CurrentWeapon){
            case WeaponType.Sword:
                controller = swordAnimatorController;
                break;
            case WeaponType.Bow:
                controller = bowAnimatorController;
                break;
            default:
                controller = unarmedAnimatorController;
                break;        
        }

        // No need to change if it's already set
        if (animator.runtimeAnimatorController == controller) return;

        if (animator.isInitialized){
            animator.runtimeAnimatorController = controller;
            return;
        }

        AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
        animator.runtimeAnimatorController = controller;

        // Reset to Idle if we were attacking
        if (currentState.IsName("Attack")){ 
            animator.Play("Idle", 0, 0f);
        }else{
            // Preserve the current state and normalized time when switching controllers
            animator.Play(currentState.fullPathHash, 0, currentState.normalizedTime % 1f);
        }
    }

    // Draw the sword range in editor
    void OawGizmosSelected(){
        if (swordAttackPoint == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(swordAttackPoint.position, swordAttackRange);
    }

    void OnAttack(InputValue value){   
        if (!value.isPressed) return; // Only trigger on button press, not release
        if (animator.GetBool("isClimbing")) return; // Prevent shooting while climbing
        
        if (Time.time < lastShootTime +  shootCooldown) return; // Prevent shooting too quickly
        lastShootTime = Time.time;

        animator.SetTrigger("Attack");        
    }

    public void ShootArrow(){
        if (Arrows <= 0) return;

        GameObject arrow = Instantiate(arrowPrefab, arrowSpawnPoint.position, Quaternion.identity);
        arrow.GetComponent<ArrowProjectile>().SetDirection(Mathf.Sign(transform.localScale.x));

        Arrows--;
        
        if (Arrows == 0){ EquipWeapon(HasSword ? WeaponType.Sword : WeaponType.None); }

        InventoryChanged?.Invoke();
    }

    /// <summary>
    /// Hit and destroy the enemies in the range
    /// </summary>
    public void SwordAttack(){
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(swordAttackPoint.position, swordAttackRange, enemyLayer);
        
        foreach (Collider2D enemy in hitEnemies){
            if (enemy.CompareTag("Enemy")){
                Destroy(enemy.gameObject);
            }    
        }
    }

    /// <summary>
    /// This method is called when player presses the "Previous" KEY 1
    /// </summary>
    /// <param name="value"></param>
    void OnPrevious(InputValue value){
        if (!value.isPressed) return;

        if (HasSword){ EquipWeapon(WeaponType.Sword); }
    }

    /// <summary>
    /// This method is called when player presses the "Next" KEY 2
    /// </summary>
    /// <param name="value"></param>
    void OnNext(InputValue value){
        if (!value.isPressed) return;

        if (Arrows > 0){ EquipWeapon(WeaponType.Bow); }
    }
}
