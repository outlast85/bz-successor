using UnityEngine;

namespace BZ.View
{
    /// <summary>
    /// Code-spawned greybox placeholder: a floor plane, a camera framing it, and a
    /// directional light. Zero scene-graph content and zero art assets — the art target
    /// is a later phase, so this is throwaway by design. Because it is all built from
    /// code (called by <see cref="Bootstrap"/>), replacing it with real art is a code
    /// edit, not scene surgery — which keeps Boot.unity ~one-GameObject small forever.
    /// </summary>
    public static class GreyboxFloor
    {
        /// <summary>Spawn the greybox floor + camera + directional light from code.</summary>
        public static void Spawn()
        {
            SpawnFloor();
            SpawnCamera();
            SpawnLight();
        }

        private static void SpawnFloor()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Greybox Floor";
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(10f, 1f, 10f);

            // The primitive ships a built-in-RP default material that renders magenta
            // under URP (Pitfall 6 family). Assign a URP Lit material if the shader is
            // present so the greybox reads as a neutral grey pad.
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit != null)
            {
                var mat = new Material(urpLit);
                mat.SetColor("_BaseColor", new Color(0.42f, 0.42f, 0.46f));
                floor.GetComponent<Renderer>().sharedMaterial = mat;
            }
        }

        private static void SpawnCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.transform.position = new Vector3(0f, 12f, -14f);
            camera.transform.rotation = Quaternion.Euler(35f, 0f, 0f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.10f, 0.10f, 0.12f);
        }

        private static void SpawnLight()
        {
            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            light.intensity = 1.0f;
        }
    }
}
