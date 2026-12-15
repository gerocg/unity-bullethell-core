using UnityEngine;
using UnityEngine.InputSystem;
using BulletHell.Combat;
using BulletHell.Data;
using BulletHell.Pooling;

namespace BulletHell.Player
{
    [RequireComponent(typeof(Health))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float normalSpeed = 8f;
        [SerializeField] private float focusSpeed = 3.5f;
        [SerializeField] private Vector2 screenPadding = new Vector2(0.4f, 0.5f);

        [Header("Weapons & Cannons")]
        [SerializeField] private ProjectilePool playerBulletPool;
        [SerializeField] private Transform centerFirePoint;
        [SerializeField] private Transform leftFirePoint;
        [SerializeField] private Transform rightFirePoint;
        [SerializeField] private GameObject leftCannonVisual;  // Opcional: sprite del cañón izquierdo
        [SerializeField] private GameObject rightCannonVisual; // Opcional: sprite del cañón derecho
        [SerializeField] private float fireRate = 0.14f;
        [SerializeField] private float bulletSpeed = 18f;

        private Camera _mainCamera;
        private Health _health;
        private Vector2 _minBounds;
        private Vector2 _maxBounds;
        private float _fireTimer;
        private int _shipEvolutionLevel = 1; // 1: Central, 2: 2 Laterales, 3: 3 Láseres, 4: 3 Láseres + Abanico leve

        public int ShipEvolutionLevel => _shipEvolutionLevel;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _health = GetComponent<Health>();
            CalculateScreenBounds();
            UpdateCannonVisuals();
        }

        private void CalculateScreenBounds()
        {
            Vector3 bottomLeft = _mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0));
            Vector3 topRight = _mainCamera.ViewportToWorldPoint(new Vector3(1, 1, 0));

            _minBounds = new Vector2(bottomLeft.x + screenPadding.x, bottomLeft.y + screenPadding.y);
            _maxBounds = new Vector2(topRight.x - screenPadding.x, topRight.y - screenPadding.y);
        }

        private void Update()
        {
            HandleMovement();
            HandleShooting();
        }

        private void HandleMovement()
        {
            Vector2 moveInput = Vector2.zero;
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveInput.y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveInput.y -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveInput.x += 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveInput.x -= 1f;

            moveInput = moveInput.normalized;

            float currentSpeed = keyboard.leftShiftKey.isPressed ? focusSpeed : normalSpeed;
            Vector3 nextPos = transform.position + (Vector3)(moveInput * (currentSpeed * Time.deltaTime));

            nextPos.x = Mathf.Clamp(nextPos.x, _minBounds.x, _maxBounds.x);
            nextPos.y = Mathf.Clamp(nextPos.y, _minBounds.y, _maxBounds.y);

            transform.position = nextPos;
        }

        private void HandleShooting()
        {
            _fireTimer -= Time.deltaTime;
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            bool isFiring = keyboard.spaceKey.isPressed || keyboard.zKey.isPressed;
            if (isFiring && _fireTimer <= 0f)
            {
                FireCannons();
                _fireTimer = fireRate;
            }
        }

        private void FireCannons()
        {
            switch (_shipEvolutionLevel)
            {
                case 1: // Nivel inicial: solo cañón central
                    playerBulletPool.SpawnProjectile(centerFirePoint.position, Vector2.up, bulletSpeed);
                    break;

                case 2: // Post-Boss 1: salen 2 cañones a los costados y dispara 2 láseres
                    playerBulletPool.SpawnProjectile(leftFirePoint.position, Vector2.up, bulletSpeed);
                    playerBulletPool.SpawnProjectile(rightFirePoint.position, Vector2.up, bulletSpeed);
                    break;

                case 3: // Post-Boss 2: 3 láseres (2 laterales + 1 central)
                    playerBulletPool.SpawnProjectile(centerFirePoint.position, Vector2.up, bulletSpeed);
                    playerBulletPool.SpawnProjectile(leftFirePoint.position, Vector2.up, bulletSpeed);
                    playerBulletPool.SpawnProjectile(rightFirePoint.position, Vector2.up, bulletSpeed);
                    break;

                default: // Post-Boss 3 (Nivel 4 antes del Modo Infinito): 3 láseres + 2 diagonales suaves
                    playerBulletPool.SpawnProjectile(centerFirePoint.position, Vector2.up, bulletSpeed);
                    playerBulletPool.SpawnProjectile(leftFirePoint.position, Vector2.up, bulletSpeed);
                    playerBulletPool.SpawnProjectile(rightFirePoint.position, Vector2.up, bulletSpeed);
                    playerBulletPool.SpawnProjectile(leftFirePoint.position, new Vector2(-0.15f, 1f), bulletSpeed);
                    playerBulletPool.SpawnProjectile(rightFirePoint.position, new Vector2(0.15f, 1f), bulletSpeed);
                    break;
            }
        }

        public void EvolveShip()
        {
            _shipEvolutionLevel = Mathf.Min(4, _shipEvolutionLevel + 1);
            UpdateCannonVisuals();
        }

        public void ApplyMinorUpgrade(UpgradeSO upgrade)
        {
            switch (upgrade.statType)
            {
                case MinorUpgradeStat.MaxHealthAndHeal:
                    _health.SetMaxHealth(_health.MaxHealth + Mathf.RoundToInt(upgrade.value));
                    break;
                case MinorUpgradeStat.MoveSpeed:
                    normalSpeed *= (1f + upgrade.value);
                    focusSpeed *= (1f + upgrade.value);
                    break;
                case MinorUpgradeStat.FireRate:
                    fireRate = Mathf.Max(0.04f, fireRate * (1f - upgrade.value));
                    break;
                case MinorUpgradeStat.BulletDamage:
                    bulletSpeed *= (1f + upgrade.value);
                    break;
            }
        }

        private void UpdateCannonVisuals()
        {
            bool hasSideCannons = _shipEvolutionLevel >= 2;
            if (leftCannonVisual != null) leftCannonVisual.SetActive(hasSideCannons);
            if (rightCannonVisual != null) rightCannonVisual.SetActive(hasSideCannons);
        }
    }
}