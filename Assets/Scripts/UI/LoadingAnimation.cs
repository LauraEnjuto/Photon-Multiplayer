using TMPro;
using UnityEngine;

/// <summary>
/// Moves the letters of a text up and down like a wave.
/// </summary>
public class LoadingAnimation : MonoBehaviour
{
    #region Inspector

    [Header("Animation")]
    [Tooltip("Speed of the wave.")]
    [SerializeField] private float waveSpeed = 3f;

    [Tooltip("Text to animate.")]
    [SerializeField] private TMP_Text loadText;

    #endregion

    #region Private Fields

    private const float WaveHeight = 10f;
    private const float WaveFrequency = 0.01f;
    private const int VerticesPerCharacter = 4;

    #endregion

    #region Unity Lifecycle

    private void Update()
    {
        //Reset the letters to their original position before moving them
        loadText.ForceMeshUpdate();

        MoveCharacters(loadText.textInfo);
        ApplyMeshes(loadText.textInfo);
    }

    #endregion

    #region Private Methods

    private void MoveCharacters(TMP_TextInfo textInfo)
    {
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo character = textInfo.characterInfo[i];
            if (!character.isVisible) continue;

            Vector3[] vertices = textInfo.meshInfo[character.materialReferenceIndex].vertices;

            for (int j = 0; j < VerticesPerCharacter; j++)
            {
                int vertexIndex = character.vertexIndex + j;
                float wavePhase = Time.time * waveSpeed + vertices[vertexIndex].x * WaveFrequency;
                vertices[vertexIndex].y += Mathf.Sin(wavePhase) * WaveHeight;
            }
        }
    }

    private void ApplyMeshes(TMP_TextInfo textInfo)
    {
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
            meshInfo.mesh.vertices = meshInfo.vertices;
            loadText.UpdateGeometry(meshInfo.mesh, i);
        }
    }

    #endregion
}
