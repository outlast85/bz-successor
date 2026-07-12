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

            // The primitive ships a built-in-RP default material that renders bright
            // MAGENTA under URP (Pitfall 6 family). Assign our COMMITTED URP Lit material
            // so the greybox reads as a neutral grey pad.
            //
            // Why a committed Resources asset, NOT a runtime `new Material(Shader.Find(...))`:
            // a shader referenced only by a string at runtime is STRIPPED from a player
            // build, so Shader.Find returned null in the standalone player and the floor
            // rendered magenta (editor PlayMode has all shaders loaded, so tests were blind
            // to it). The committed material at Assets/Resources/GreyboxFloor.mat forces the
            // URP/Lit shader into the build, and living under Resources/ guarantees the
            // asset itself is bundled (loose Assets/ files are not). Resources.Load here is
            // one-time boot code, not a hot path, so it's within the style rules.
            var mat = Resources.Load<Material>("GreyboxFloor");
            if (mat != null)
            {
                floor.GetComponent<Renderer>().sharedMaterial = mat;
            }
            else
            {
                Debug.LogWarning(
                    "[GreyboxFloor] Resources/GreyboxFloor.mat not found — the floor will use " +
                    "the primitive's built-in default material (magenta under URP). Re-run " +
                    "GreyboxMaterialSetup.CreateGreyboxMaterial to regenerate the asset.");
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
