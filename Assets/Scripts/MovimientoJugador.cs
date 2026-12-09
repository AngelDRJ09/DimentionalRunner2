using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Clase principal que controla el movimiento del jugador. Hereda de MonoBehaviour
// para poder añadirse como un componente a un objeto en la escena de Unity.
public class MovimientoJugador : MonoBehaviour
{
    // VARIABLES CONFIGURABLES EN EL INSPECTOR
    // [SerializeField] permite ver y editar variables privadas desde el Inspector de Unity.

    [SerializeField] private Rigidbody2D rb; // Referencia al componente de físicas 2D que mueve al personaje.
    [SerializeField] private Transform GFX;
    [SerializeField] private float jumpForce = 10f; // Fuerza o velocidad inicial con la que el personaje salta hacia arriba.
    [SerializeField] private LayerMask groundLayer; // Filtro de capas (Layers) que define qué objetos se consideran "suelo".
    [SerializeField] private Transform feetPos; // Posición (coordenadas) de un objeto vacío colocado en los pies del jugador.
    [SerializeField] private float groundDistance = 0.25f; // Radio del círculo invisible bajo los pies que detecta el suelo.
    [SerializeField] private float jumpTime = 0.3f; // Tiempo máximo (en segundos) que puedes mantener el botón para saltar más alto.
    [SerializeField] private float crouchHeight = 0.5f;

    // VARIABLES INTERNAS DE ESTADO
    private bool isGrounded = false; // Indica si los pies están tocando el suelo (true) o en el aire (false).
    private bool isJumping = false; // Indica si el jugador se encuentra actualmente ejecutando un salto.
    private float jumpTimer; // Cronómetro que cuenta cuánto tiempo llevas manteniendo presionado el botón de salto.

    // Update() es un método propio de Unity que se ejecuta automáticamente en cada fotograma (frame) del juego.
    private void Update()
    {
        // Dibuja un círculo invisible en 'feetPos' con radio 'groundDistance'.
        // Devuelve 'true' si ese círculo toca algún collider perteneciente a 'groundLayer'.
        isGrounded = Physics2D.OverlapCircle(feetPos.position, groundDistance, groundLayer);

        #region JUMPING

        // 1. INICIO DEL SALTO:
        // Si el jugador está tocando el suelo Y acaba de presionar el botón de salto (barra espaciadora por defecto):
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            isJumping = true; // Activamos el estado de salto.
            rb.linearVelocity = Vector2.up * jumpForce; // Aplicamos velocidad hacia arriba (eje Y positivo).
        }

        // 2. SALTO VARIABLE (MANTENER PRESIONADO PARA SALTAR MÁS ALTO):
        // Mientras el jugador siga en estado de salto Y mantenga presionado el botón:
        if (isJumping && Input.GetButton("Jump"))
        {
            // Si el cronómetro aún no supera el tiempo máximo permitido (jumpTime):
            if (jumpTimer < jumpTime)
            {
                rb.linearVelocity = Vector2.up * jumpForce; // Mantiene el impulso hacia arriba.
                jumpTimer += Time.deltaTime; // Suma al cronómetro el tiempo transcurrido desde el último fotograma.
            }
            else
            {
                isJumping = false; // Si se acabó el tiempo máximo, termina el impulso del salto.
            }
        }

        // 3. SOLTAR EL BOTÓN DE SALTO:
        // Si el jugador suelta la tecla de salto antes de llegar a la altura máxima:
        if (Input.GetButtonUp("Jump"))
        {
            isJumping = false; // Corta el impulso de salto inmediatamente (permite hacer saltos cortos).
            jumpTimer = 0; // Reinicia el cronómetro a 0 para el siguiente salto.
        }

        #endregion

        #region CROUCHING
        if (isGrounded && Input.GetButtonDown("Crouch")){
            GFX.localScale = new Vector3(GFX.localScale.x, crouchHeight, GFX.localScale.z);

             if(isJumping){
                GFX.localScale = new Vector3(GFX.localScale.x, 1f, GFX.localScale.z);
            }

        }

       

        if (Input.GetButtonUp("Crouch")){
            GFX.localScale = new Vector3(GFX.localScale.x, 1f, GFX.localScale.z);
        }

        #endregion
    }
}