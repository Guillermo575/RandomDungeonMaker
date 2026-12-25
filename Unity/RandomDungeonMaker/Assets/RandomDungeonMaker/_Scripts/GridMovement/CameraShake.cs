using UnityEngine;
namespace GridMovement
{
    /// <summary>
    /// Componente para crear efecto de vibración de cámara al chocar con paredes
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private Vector3 originalPosition;
        private float shakeTimeRemaining;
        private float shakePower;
        private bool isShaking;

        private void Start()
        {
            originalPosition = transform.localPosition;
        }

        private void Update()
        {
            if (isShaking)
            {
                if (shakeTimeRemaining > 0)
                {
                    // Generar offset aleatorio
                    float offsetX = Random.Range(-1f, 1f) * shakePower;
                    float offsetY = Random.Range(-1f, 1f) * shakePower;
                    float offsetZ = Random.Range(-1f, 1f) * shakePower;

                    transform.localPosition = originalPosition + new Vector3(offsetX, offsetY, offsetZ);

                    shakeTimeRemaining -= Time.deltaTime;
                }
                else
                {
                    // Terminar shake
                    isShaking = false;
                    transform.localPosition = originalPosition;
                }
            }
        }

        /// <summary>
        /// Inicia el efecto de vibración de la cámara
        /// </summary>
        /// <param name="intensity">Intensidad de la vibración</param>
        /// <param name="duration">Duración de la vibración en segundos</param>
        public void Shake(float intensity, float duration)
        {
            originalPosition = transform.localPosition;
            shakePower = intensity;
            shakeTimeRemaining = duration;
            isShaking = true;
        }

        /// <summary>
        /// Detiene inmediatamente el efecto de vibración
        /// </summary>
        public void StopShake()
        {
            isShaking = false;
            transform.localPosition = originalPosition;
        }
    }
}
