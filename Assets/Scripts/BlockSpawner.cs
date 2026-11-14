using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject jumpBlockPrefab;
    public GameObject overheadBlockPrefab;

    void Start()
    {
        if (jumpBlockPrefab == null || overheadBlockPrefab == null)
        {
            Debug.LogWarning("Beim Blockspawner fehlen Block-Prefabs.");
            return;
        }

        float[] positions =
        {
            8f, 20f, 32f, 44f, 56f,
            67f, 78f, 89f, 100f, 111f,
            121f, 131f, 141f, 151f, 161f,
            170f, 179f, 188f, 195f, 207f, 219f, 231f, 244f, 255f
        };

        // Der Zufall entscheidet, mit welchem Blocktyp wir anfangen.
        bool firstIsJumpBlock = Random.Range(0, 2) == 0;

        for (int i = 0; i < positions.Length; i++)
        {
            float x = positions[i] + Random.Range(-1f, 1f);

            // Die ersten zwei Blöcke zeigen beide Hindernistypen.
            bool isJumpBlock;

            if (i == 0)
            {
                isJumpBlock = firstIsJumpBlock;
            }
            else if (i == 1)
            {
                isJumpBlock = !firstIsJumpBlock;
            }
            else
            {
                isJumpBlock = Random.Range(0, 2) == 0;
            }

            if (isJumpBlock)
            {
                Instantiate(jumpBlockPrefab,
                    new Vector3(x, -2.15f, 0f), Quaternion.identity);
            }
            else
            {
                Instantiate(overheadBlockPrefab,
                    new Vector3(x, 0.95f, 0f), Quaternion.identity);
            }
        }
    }
}
