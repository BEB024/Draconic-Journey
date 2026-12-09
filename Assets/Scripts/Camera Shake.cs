using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] float shakeDuration = 0.5f;
    [SerializeField] float shakeMagnitude = 0.5f;
    [SerializeField] float shakePlayer = 5f;

    Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
    }

    public void Play(bool isPlayer)
    {
        if (isPlayer)
        {
            StartCoroutine(ShakeCamera(true));
        }
        else
        {
            StartCoroutine(ShakeCamera(false));
        }
    }

    IEnumerator ShakeCamera(bool isPlayer)
    {
        float timeElapsed = 0;
        if (isPlayer)
        {
            while (timeElapsed < shakeDuration * shakePlayer)
            {
                transform.position = initialPosition + (Vector3)Random.insideUnitCircle * shakeMagnitude * shakePlayer;
                timeElapsed += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        else
        {
            while (timeElapsed < shakeDuration)
            {
                transform.position = initialPosition + (Vector3)Random.insideUnitCircle * shakeMagnitude;
                timeElapsed += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        transform.position = initialPosition;
    }
}
