using UnityEngine;

[System.Serializable]
public class ImpactEffect
{
    public string name;                
    public LayerMask layers;      
    public GameObject impactVFX;       
    public AudioClip impactAudio;       
    public float vfxLifeTime = 2f;
    public float audioVolume = 1f;
}
