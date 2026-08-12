using UnityEngine;
using System.Collections.Generic;

public class FireEffectHandler : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] AudioClip fireSound;
    [SerializeField] List<GameObject> fireVFX;
    [SerializeField] Vector2 offset;
    public int vfxSelected;
    public Vector2 direction;
    [SerializeField] string fireSoundSource;
    private Dictionary<int, GameObject> vfxDictionary = new Dictionary<int, GameObject>();
    private Rigidbody2D rb;

    void Start()
    {
        for (int i = 0; i < fireVFX.Count; i++)
        {
            vfxDictionary.Add(i, fireVFX[i]);
        }
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Play()
    {
        //UI Handler
        if (fireSound)
        {
            var audioSource = GameObject.Find(fireSoundSource);
            if (audioSource && audioSource.TryGetComponent<AudioSource>(out AudioSource source))
            {
                source.PlayOneShot(fireSound);
            }
        }

        //VFX Handler
        if (fireVFX != null && fireVFX.Count > 0)
        {
            if (vfxDictionary.TryGetValue(vfxSelected, out GameObject selectedVFX))
            {
                Quaternion rotation = Quaternion.FromToRotation(Vector3.up, -rb.linearVelocity.normalized);
                Instantiate(selectedVFX, transform.position + new Vector3(offset.x, offset.y, 0), rotation);
            }
            else
            {
                Debug.LogWarning($"VFX with index {vfxSelected} not found in the dictionary.");
            }
        }
    }

    public void Play(Vector2 dir)
    {
        direction = dir;
        //UI Handler
        if (fireSound)
        {
            var audioSource = GameObject.Find(fireSoundSource);
            if (audioSource && audioSource.TryGetComponent<AudioSource>(out AudioSource source))
            {
                source.PlayOneShot(fireSound);
            }
        }

        //VFX Handler
        if (fireVFX != null && fireVFX.Count > 0)
        {
            if (vfxDictionary.TryGetValue(vfxSelected, out GameObject selectedVFX))
            {
                Quaternion rotation = Quaternion.FromToRotation(Vector2.up, dir);
                Instantiate(selectedVFX, transform.position + new Vector3(offset.x, offset.y, 0), rotation);
            }
            else
            {
                Debug.LogWarning($"VFX with index {vfxSelected} not found in the dictionary.");
            }
        }
    }
}
