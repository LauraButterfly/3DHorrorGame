using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroSceneOne : MonoBehaviour
{
    [SerializeField] private Camera introCamera;

    [SerializeField] private Transform cameraStart;
    [SerializeField] private Transform cameraEnd;

    [SerializeField] private TMP_Text introText;
    [SerializeField] public string text;
    [SerializeField] public string nextScene;

    [SerializeField] private float moveDuration = 3f;
    [SerializeField] private float holdDuration = 2f;

    private void Start()
    {
        StartCoroutine(PlayShot());
    }

    private IEnumerator PlayShot()
    {
        introCamera.transform.position = cameraStart.position;
        introCamera.transform.rotation = cameraStart.rotation;

        introText.text = "";
        
        float timer = 0f;

        while (timer < moveDuration)
        {
            timer += Time.deltaTime;

            float t = timer / moveDuration;

            introCamera.transform.position = Vector3.Lerp(
                cameraStart.position,
                cameraEnd.position,
                t
            );

            introCamera.transform.rotation = Quaternion.Lerp(
                cameraStart.rotation,
                cameraEnd.rotation,
                t
            );

            yield return null;
        }

        introText.text = text;

        yield return new WaitForSeconds(holdDuration);

        SceneManager.LoadScene(nextScene);
    }
}