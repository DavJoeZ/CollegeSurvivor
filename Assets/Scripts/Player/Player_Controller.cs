using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[SelectionBase]

public class Player_Controller : MonoBehaviour
{
    #region Editor Data
    public const float DEFAULT_MOVESPEED = 5f;

    #endregion

    #region Internal Data
    private Vector2 _moveDir = Vector2.zero;

    [HideInInspector]
    public Vector2 LastMovedVector;
    [HideInInspector]
    public float LastHorizontalVector;
    [HideInInspector]
    public float LastVerticalVector;

    // Refrences
    Rigidbody2D rb;
    Player_Stats player;

    #endregion

    protected void Start()
    {
        player = GetComponent<Player_Stats>();
        rb = GetComponent<Rigidbody2D>();
        LastMovedVector = new Vector2(1,0f);        // Agar ketika game dimulai dan player tidak bergerak, projektil tetap bergerak
    }

    public Vector2 GetMoveDirection()
    {
        return _moveDir;
    }

    #region Tick
    private void Update()
    {
        GatherInput();
    }

    private void FixedUpdate()
    {
        MovementUpdate();
    }
    #endregion

    #region Input Logic
    private void GatherInput()
    {
        if(GameManager.instance.isGameOver)
        {
            return;
        }

        float moveX= Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        _moveDir = new Vector2(moveX, moveY).normalized;

        if(_moveDir.x != 0)
        {
            LastHorizontalVector = _moveDir.x;
            LastMovedVector = new Vector2(LastHorizontalVector, 0f);    // Last Moved X
        }

        if (_moveDir.y != 0)
        {
            LastVerticalVector = _moveDir.y;
            LastMovedVector = new Vector2(0f, LastVerticalVector);      // Last Moved Y
        }

        if (_moveDir.x != 0 && _moveDir.y != 0)
        {
            LastMovedVector = new Vector2(LastHorizontalVector, LastVerticalVector);    // While moving
        }
    }
    #endregion

    #region Movement Logic
    private void MovementUpdate()
    {
        if(GameManager.instance.isGameOver)
        {
            return;
        }

        rb.linearVelocity = _moveDir * DEFAULT_MOVESPEED * player.Stats.moveSpeed;
    }
    #endregion
}
