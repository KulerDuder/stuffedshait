using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class JugadorFPSProcedural : MonoBehaviour
{
    [Header("Posicion inicial")]
    public Vector3 posicionSpawn = new Vector3(0f, 1.1f, 0f);

    [Header("Movimiento")]
    public float velocidadCaminar = 5.5f;
    public float velocidadCorrer = 9f;
    public float fuerzaSalto = 5.5f;
    public float gravedad = -18f;

    [Header("Camara")]
    public float sensibilidadRaton = 2.0f;
    public float alturaOjos = 0.7f;

    private CharacterController controller;
    private Transform camaraTransform;
    private float rotacionVertical = 0f;
    private float velocidadVertical = 0f;

    void Start()
    {
        ConstruirJugador();
        BloquearCursor(true);
    }

    void ConstruirJugador()
    {
        // Desactivar camaras previas de la escena sin usar FindObjectsSortMode
        foreach (Camera camExistente in FindObjectsByType<Camera>())
        {
            camExistente.gameObject.SetActive(false);
        }

        GameObject jugadorObj = new GameObject("Jugador_FPS");
        jugadorObj.transform.position = posicionSpawn;

        controller = jugadorObj.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.35f;
        controller.center = Vector3.zero;
        controller.stepOffset = 0.3f;

        // Crear camara en primera persona a la altura de los ojos
        GameObject camObj = new GameObject("Camara_FPS");
        camObj.transform.SetParent(jugadorObj.transform);
        camObj.transform.localPosition = new Vector3(0f, alturaOjos, 0f);
        camObj.transform.localRotation = Quaternion.identity;

        Camera cam = camObj.AddComponent<Camera>();
        cam.nearClipPlane = 0.1f;
        cam.fieldOfView = 70f;
        camObj.AddComponent<AudioListener>();

        camaraTransform = camObj.transform;
    }

    void Update()
    {
        if (controller == null || camaraTransform == null) return;

        GestionarCursor();
        ProcesarMirada();
        ProcesarMovimiento();
    }

    void GestionarCursor()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            BloquearCursor(false);
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            BloquearCursor(true);
#else
        if (Input.GetKeyDown(KeyCode.Escape))
            BloquearCursor(false);
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            BloquearCursor(true);
#endif
    }

    void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }

    void ProcesarMirada()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 deltaRaton = ObtenerDeltaRaton();
        float mouseX = deltaRaton.x * sensibilidadRaton * 0.1f;
        float mouseY = deltaRaton.y * sensibilidadRaton * 0.1f;

        rotacionVertical -= mouseY;
        rotacionVertical = Mathf.Clamp(rotacionVertical, -88f, 88f);

        camaraTransform.localRotation = Quaternion.Euler(rotacionVertical, 0f, 0f);
        controller.transform.Rotate(Vector3.up * mouseX);
    }

    void ProcesarMovimiento()
    {
        Vector2 inputMove = ObtenerInputMovimiento();
        bool corriendo = ObtenerInputCorrer();
        bool saltar = ObtenerInputSalto();

        float velocidadActual = corriendo ? velocidadCorrer : velocidadCaminar;
        Vector3 direccion = (controller.transform.right * inputMove.x + controller.transform.forward * inputMove.y).normalized;

        if (controller.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }

        if (controller.isGrounded && saltar)
        {
            velocidadVertical = fuerzaSalto;
        }

        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimientoFinal = (direccion * velocidadActual) + (Vector3.up * velocidadVertical);
        controller.Move(movimientoFinal * Time.deltaTime);
    }

    Vector2 ObtenerInputMovimiento()
    {
        Vector2 move = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) move.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) move.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) move.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) move.x -= 1f;
        }
#else
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");
#endif
        return move;
    }

    Vector2 ObtenerDeltaRaton()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
            return Mouse.current.delta.ReadValue();
        return Vector2.zero;
#else
        return new Vector2(Input.GetAxis("Mouse X") * 10f, Input.GetAxis("Mouse Y") * 10f);
#endif
    }

    bool ObtenerInputCorrer()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
#else
        return Input.GetKey(KeyCode.LeftShift);
#endif
    }

    bool ObtenerInputSalto()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetButtonDown("Jump");
#endif
    }
}