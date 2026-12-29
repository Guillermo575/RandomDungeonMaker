using UnityEngine;
using UnityEngine;

namespace GridMovement
{
    /// <summary>
    /// Componente para crear efecto de vibración de cámara al chocar con paredes
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        [Header("Shake Defaults")]
        [SerializeField] private float defaultIntensity = 0.08f;
        [SerializeField] private float defaultDuration = 0.12f;

        [Header("Shake Tuning")]
        [SerializeField] private float shakeSpeed = 30f;
        [SerializeField] private float returnSpeed = 22f;
        [SerializeField] private float shakeFrequency = 45f;
        [SerializeField] private float hitCooldown = 0.05f;
        [SerializeField] private bool allowRetriggerWhileShaking = false;
        [SerializeField] private bool affectZAxis = true;

        private Vector3 originalPosition;
        private Vector3 currentOffset;
        private Vector3 targetOffset;
        private float timeUntilNextOffset;
        private float currentIntensity;
        private float lastShakeTime = -Mathf.Infinity;
        private float shakeTimeRemaining;
        private bool isShaking;

        private void Awake()
        {
            originalPosition = transform.localPosition;
        }

        private void Update()
        {
            if (isShaking)
            {
                if (shakeTimeRemaining > 0f)
                {
                    shakeTimeRemaining -= Time.deltaTime;
                    timeUntilNextOffset -= Time.deltaTime;

                    if (timeUntilNextOffset <= 0f)
                    {
                        targetOffset = GenerateRandomOffset(currentIntensity);
                        timeUntilNextOffset = shakeFrequency > 0f ? 1f / shakeFrequency : 0f;
                    }

                    currentOffset = Vector3.Lerp(currentOffset, targetOffset, Time.deltaTime * shakeSpeed);
                }
                else
                {
                    isShaking = false;
                    currentIntensity = 0f;
                    targetOffset = Vector3.zero;
                }
            }

            currentOffset = Vector3.Lerp(currentOffset, Vector3.zero, Time.deltaTime * returnSpeed);
            transform.localPosition = originalPosition + currentOffset;

            if (!isShaking && currentOffset.sqrMagnitude < 0.000001f)
            {
                currentOffset = Vector3.zero;
                transform.localPosition = originalPosition;
            }
        }

        private Vector3 GenerateRandomOffset(float intensity)
        {
            float offsetX = Random.Range(-1f, 1f) * intensity;
            float offsetY = Random.Range(-1f, 1f) * intensity;
            float offsetZ = affectZAxis ? Random.Range(-1f, 1f) * intensity : 0f;

            return new Vector3(offsetX, offsetY, offsetZ);
        }

        public void Shake()
        {
            Shake(defaultIntensity, defaultDuration);
        }

        /// <summary>
        /// Inicia el efecto de vibración de la cámara
        /// </summary>
        /// <param name="intensity">Intensidad de la vibración</param>
        /// <param name="duration">Duración de la vibración en segundos</param>
        public void Shake(float intensity, float duration)
        {
            float currentTime = Time.time;

            if (currentTime - lastShakeTime < hitCooldown)
            {
                return;
            }

            if (isShaking && !allowRetriggerWhileShaking)
            {
                return;
            }

            lastShakeTime = currentTime;

            if (!isShaking)
            {
                originalPosition = transform.localPosition - currentOffset;
                currentOffset = Vector3.zero;
            }

            currentIntensity = Mathf.Max(0f, intensity);
            shakeTimeRemaining = duration;
            isShaking = true;
            timeUntilNextOffset = 0f;
        }

        /// <summary>
        /// Detiene inmediatamente el efecto de vibración
        /// </summary>
        public void StopShake()
        {
            isShaking = false;
            currentIntensity = 0f;
            targetOffset = Vector3.zero;
            currentOffset = Vector3.zero;
            transform.localPosition = originalPosition;
        }
    }
}
