using UnityEngine;
namespace CrystalForest
{
    public sealed class CrystalVisual : MonoBehaviour
    {
        public Transform model;
        public Material burstMaterial;
        Vector3 origin;
        void Awake() { if (model) origin = model.localPosition; }
        void Update()
        {
            if (!model) return;
            model.Rotate(0, 32 * Time.deltaTime, 0, Space.Self);
            model.localPosition = origin + Vector3.up * (Mathf.Sin(Time.time * 2 + transform.position.x) * .14f);
        }
        public void CollectEffect()
        {
            var go = new GameObject("Destello de recolección");
            go.transform.position = transform.position + Vector3.up;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = false; main.duration = .5f; main.startLifetime = .55f;
            main.startSpeed = 2.2f; main.startSize = .09f; main.startColor = new Color(.3f, 1, .85f);
            var emission = ps.emission; emission.rateOverTime = 0; emission.SetBursts(new[] { new ParticleSystem.Burst(0, 24) });
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = burstMaterial;
            ps.Play(); Destroy(go, 1.5f);
        }
    }
}
