using UnityEngine;
using UnityEngine.InputSystem;

public class PrimeraPersona : MonoBehaviour
{
    public float velocidad = 8f;
    public float sensibilidadMouse = 2f;
    public float limiteArriba = 80f;
    public float limiteAbajo = -80f;
    public float fuerzaSalto = 5f;

    private CharacterController controller;
    private Camera camaraPrincipal;
    private float rotacionX = 0f;
    private float rotacionY = 0f;
    private float velocidadVertical = 0f;
    private bool juegoActivo = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        camaraPrincipal = Camera.main;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (!juegoActivo || Time.timeScale == 0f) return;

        Keyboard teclado = Keyboard.current;
        Mouse raton = Mouse.current;

        // Movimiento WASD / Flechas
        float horizontal = 0f;
        float vertical = 0f;

        if (teclado != null)
        {
            if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) horizontal += 1f;
            if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) horizontal -= 1f;
            if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) vertical += 1f;
            if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) vertical -= 1f;
        }

        Vector3 mover = transform.right * horizontal + transform.forward * vertical;
        if (mover.sqrMagnitude > 1f)
            mover.Normalize();

        mover *= velocidad;

        // Gravedad y salto
        if (controller.isGrounded)
        {
            velocidadVertical = -2f;

            if (teclado != null && teclado.spaceKey.wasPressedThisFrame)
            {
                velocidadVertical = fuerzaSalto;
            }
        }
        else
        {
            velocidadVertical -= 9.8f * Time.deltaTime;
        }

        mover.y = velocidadVertical;
        controller.Move(mover * Time.deltaTime);

        // Rotación de cámara con el mouse
        if (raton != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 deltaRaton = raton.delta.ReadValue();
            float mouseX = deltaRaton.x * 0.1f * sensibilidadMouse;
            float mouseY = deltaRaton.y * 0.1f * sensibilidadMouse;

            rotacionY += mouseX;
            rotacionX -= mouseY;
            rotacionX = Mathf.Clamp(rotacionX, limiteAbajo, limiteArriba);

            transform.rotation = Quaternion.Euler(0f, rotacionY, 0f);
            if (camaraPrincipal != null)
            {
                camaraPrincipal.transform.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);
            }
        }
    }

    public void ActivarJuego()
    {
        juegoActivo = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Debug.Log("Jugador activado");
    }
}