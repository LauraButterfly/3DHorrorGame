using UnityEngine;
using UnityEngine.InputSystem;

public class PaintingKeyManager : MonoBehaviour
{
    public GameObject[] paintings;

    private GameObject keyPainting;

    public ObjectKey key;

    void Start()
    {
        int randomIndex = Random.Range(0, paintings.Length);

        keyPainting = paintings[randomIndex];
        Vector3 paintingLoc = keyPainting.transform.position;

        key.transform.position = paintingLoc;

    }
}
