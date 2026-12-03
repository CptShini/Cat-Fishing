using Assets.Scripts.Audio.SFX;
using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerMovementAquarium : DataPersistenceObject
{
    public static PlayerMovementAquarium Instance { get; private set; }
    
    public Tilemap groundTilemap;
    
    public float moveSpeed = 5f;
    
    private Vector2 _moveInput;
    private bool _canMove;

    private Rigidbody2D _rb;
    private SpriteRenderer _renderer;
    private Animator _animator;
    private CapsuleCollider2D _collider;

    private void Awake()
    {
        if (Instance && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        _rb = GetComponent<Rigidbody2D>();
        _renderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<CapsuleCollider2D>();
        _canMove = true;
    }

    void FixedUpdate()
    {
        if (!_canMove) return;
        
        if (PauseController.IsGamePaused)
        {
            _rb.linearVelocity = Vector2.zero;
            _animator.SetBool("isWalking", false);
            SFXManager.Instance.FadeOutLoop(SFXId.Walk);
            return;
        }

        Vector2 movement = _moveInput.normalized * moveSpeed;
        Vector2 targetPosition = _rb.position + movement * Time.fixedDeltaTime;

        if (CanMoveTo(targetPosition)) 
            _rb.MovePosition(targetPosition);
        
        bool isWalking = _moveInput != Vector2.zero;
        _animator.SetBool("isWalking", isWalking);
        if (isWalking)
            SFXManager.Instance.Play(SFXId.Walk);
        else
            SFXManager.Instance.FadeOutLoop(SFXId.Walk);
    }

    bool CanMoveTo(Vector2 position)
    {
        Bounds bounds = _collider.bounds;

        Vector2 offset = position - _rb.position;

        Vector2 min = (Vector2)bounds.min + offset;
        Vector2 max = (Vector2)bounds.max + offset;

        Vector3Int minCell = groundTilemap.WorldToCell(min);
        Vector3Int maxCell = groundTilemap.WorldToCell(max);

        for (int x = minCell.x; x <= maxCell.x; x++)
        {
            for (int y = minCell.y; y <= maxCell.y; y++)
            {
                if (!groundTilemap.HasTile(new(x, y, 0)))
                    return false;
            }
        }

        return true;
    }

    public void MoveTo(Vector2 position)
    {
        if (!CanMoveTo(position)) return;
        
        transform.position = position;
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (!_canMove) return;
        
        _moveInput = context.ReadValue<Vector2>();
        
        if(context.canceled)
        {
            _animator.SetBool("isWalking", false);
            _animator.SetFloat("LastInputX", _moveInput.x);
            _animator.SetFloat("LastInputY", _moveInput.y);
        }

        _moveInput = context.ReadValue<Vector2>();
        _animator.SetFloat("InputX", _moveInput.x);
        _animator.SetFloat("InputY", _moveInput.y);
    }

    public void ToggleMovement()
    {
        _canMove = !_canMove;
        _renderer.enabled = _canMove;
        _rb.bodyType = _canMove ? RigidbodyType2D.Dynamic : RigidbodyType2D.Kinematic;

        if (_canMove) return;
        
        _moveInput = Vector2.zero;
        SFXManager.Instance.FadeOutLoop(SFXId.Walk);
    }

    protected override void Load(GameData data) => transform.position = data.AquariumPlayerPosition;
    protected override void Save(ref GameData data) => data.AquariumPlayerPosition = transform.position;
}