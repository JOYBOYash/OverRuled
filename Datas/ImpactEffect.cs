using UnityEngine;

[System.Serializable]
public class ImpactEffect
{
    public string name;                // For Inspector clarity
    public LayerMask layers;            // Which layers this applies to
    public GameObject impactVFX;        // VFX prefab
    public AudioClip impactAudio;       // Audio clip
    public float vfxLifeTime = 2f;
    public float audioVolume = 1f;
}
