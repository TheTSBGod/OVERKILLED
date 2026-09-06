using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    //private InputAction missles;
    private InputAction controllerTest;
    private InputAction verticalAttack;
    private InputAction dash;
    private InputAction attack;
    private InputAction jump;
    private InputAction move;
    private Rigidbody2D rb;
    private InputAction enter;
    public LoadScenes loadScenes;
    public HeroManager heroManager;
    private bool colidingEnterZone = false;
    private bool isIn;
    private string enteringZone;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enter = InputSystem.actions.FindAction("Enter");
        dash = InputSystem.actions.FindAction("Dash");
        jump = InputSystem.actions.FindAction("Jump");
        move = InputSystem.actions.FindAction("Move");
        attack = InputSystem.actions.FindAction("Attack");
        verticalAttack = InputSystem.actions.FindAction("VerticalAttack");
        controllerTest = InputSystem.actions.FindAction("MoveController");
        //missles = InputSystem.actions.FindAction("Missles");

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("upTransition") && !colidingEnterZone)
        {
            isIn = true;
            colidingEnterZone = true;
            enteringZone = collision.name;
        }
    }
    private void Update()
    {
        if (enter.WasPressedThisFrame() && isIn)
        {
            loadScenes.StartCoroutine("UnloadScene", enteringZone);
        }
        if (jump.WasPressedThisFrame())
        {
            heroManager.Jump();
            heroManager.isJumping = true;
        }
        if (jump.WasReleasedThisFrame())
        {
            heroManager.isJumping = false;
        }
        if (attack.WasPressedThisFrame())
        {
            heroManager.Attack();
        }
        //if ()
        //{

        //}
        if (dash.WasPressedThisFrame())
        {
            if (heroManager.CanDash) return;
            heroManager.Dash();
        }
        //if (missles.WasPressedThisFrame())
        //{
        //    if (heroManager.CanMissle) return;
        //    heroManager.Missles();
        //}
        if (move.WasPressedThisFrame())
        {
            //heroManager.facingDirection = move.ReadValue<Vector2>();
            heroManager.ChangeFacingDirection();
        }
        if (verticalAttack.WasPerformedThisFrame())
        {
            heroManager.wsg = (int)verticalAttack.ReadValue<float>();
            heroManager.VerticalAttack();
        }
        if (verticalAttack.WasReleasedThisFrame())
        {
            heroManager.wsg = 0;
            heroManager.UnVerticalAttack();
        }
    }
}
