using UnityEngine;
using UnityEngine.InputSystem;
using BulletHell.Pooling;

namespace BulletHell.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float normalSpeed = 8f;
        [SerializeField] private float focusSpeed = 3.5f;
        [SerializeField] private Vector2 screenPadding = new Vector2(0.4f, 0.5f);

        [Header("Combat")]
        [SerializeField] private ProjectilePool playerBulletPool;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireRate = 0.08f;
        [SerializeField] private float bulletSpeed = 18f;

        private Camera _mainCamera;
        private Vector2 _minBounds;
        private Vector2 _maxBounds;
        private float _fireTimer;

        private void Awake()
        {
            _mainCamera = Camera.main;
            CalculateScreenBounds();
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
                playerBulletPool.SpawnProjectile(firePoint.position, Vector2.up, bulletSpeed);
                _fireTimer = fireRate;
            }
        }
    }
}