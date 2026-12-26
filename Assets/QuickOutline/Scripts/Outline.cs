
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public class Outline : MonoBehaviour
{
    public enum Mode
    {
        OutlineAll,
        OutlineVisible,
        OutlineHidden,
        OutlineAndSilhouette,
        SilhouetteOnly
    }

    [SerializeField] private Mode outlineMode;
    [SerializeField] private Color outlineColor = Color.white;
    [SerializeField, Range(0f, 10f)] private float outlineWidth = 2f;

    public Mode OutlineMode
    {
        get => outlineMode;
        set { outlineMode = value; UpdateProperties(); }
    }

    public Color OutlineColor
    {
        get => outlineColor;
        set { outlineColor = value; UpdateProperties(); }
    }

    public float OutlineWidth
    {
        get => outlineWidth;
        set { outlineWidth = value; UpdateProperties(); }
    }

    private Material maskMaterial;
    private Material fillMaterial;

    private readonly Dictionary<Renderer, Material[]> originalMaterials = new();
    private readonly List<Mesh> generatedMeshes = new();

    private bool initialized;
    private bool applied;

    private void Awake()
    {
        Material mask = Resources.Load<Material>("Materials/OutlineMask");
        Material fill = Resources.Load<Material>("Materials/OutlineFill");

        if (mask == null || fill == null)
        {
            Debug.LogError("QuickOutline: Missing outline materials in Resources/Materials.", this);
            enabled = false;
            return;
        }

        maskMaterial = Instantiate(mask);
        fillMaterial = Instantiate(fill);

        maskMaterial.name = "OutlineMask (Instance)";
        fillMaterial.name = "OutlineFill (Instance)";

        PrepareMeshes();

        initialized = true;
        UpdateProperties();
    }

    private void PrepareMeshes()
    {
        foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>(true))
        {
            if (filter.sharedMesh == null)
                continue;

            Mesh mesh = Instantiate(filter.sharedMesh);
            mesh.name = filter.sharedMesh.name + " (Outline Runtime)";

            filter.sharedMesh = mesh;
            generatedMeshes.Add(mesh);

            if (mesh.normals == null || mesh.normals.Length != mesh.vertexCount)
                mesh.RecalculateNormals();

            mesh.SetUVs(3, CalculateSmoothNormals(mesh));

            CombineSubmeshes(mesh, filter.GetComponent<Renderer>());
        }

        foreach (SkinnedMeshRenderer renderer in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (renderer.sharedMesh == null)
                continue;

            Mesh mesh = Instantiate(renderer.sharedMesh);
            mesh.name = renderer.sharedMesh.name + " (Outline Runtime)";

            renderer.sharedMesh = mesh;
            generatedMeshes.Add(mesh);

            mesh.uv4 = new Vector2[mesh.vertexCount];

            CombineSubmeshes(mesh, renderer);
        }
    }

    private List<Vector3> CalculateSmoothNormals(Mesh mesh)
    {
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;

        Dictionary<Vector3, List<int>> groups = new();

        for (int i = 0; i < vertices.Length; i++)
        {
            if (!groups.TryGetValue(vertices[i], out List<int> group))
            {
                group = new List<int>();
                groups.Add(vertices[i], group);
            }

            group.Add(i);
        }

        Vector3[] smoothNormals = (Vector3[])normals.Clone();

        foreach (List<int> group in groups.Values)
        {
            if (group.Count <= 1)
                continue;

            Vector3 average = Vector3.zero;

            foreach (int index in group)
                average += normals[index];

            average.Normalize();

            foreach (int index in group)
                smoothNormals[index] = average;
        }

        return new List<Vector3>(smoothNormals);
    }

    private void CombineSubmeshes(Mesh mesh, Renderer renderer)
    {
        if (renderer == null || mesh.subMeshCount <= 1)
            return;

        if (mesh.subMeshCount > renderer.sharedMaterials.Length)
            return;

        int originalSubmeshCount = mesh.subMeshCount;

        mesh.subMeshCount++;

        mesh.SetTriangles(mesh.triangles, originalSubmeshCount, false);
    }

    private void OnEnable()
    {
        if (!initialized || applied)
            return;

        ApplyMaterials();
    }

    private void ApplyMaterials()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in renderers)
        {
            if (!originalMaterials.ContainsKey(renderer))
                originalMaterials.Add(renderer, renderer.sharedMaterials);

            Material[] materials = renderer.sharedMaterials;

            Material[] updated = new Material[materials.Length + 2];

            Array.Copy(materials, updated, materials.Length);

            updated[updated.Length - 2] = maskMaterial;
            updated[updated.Length - 1] = fillMaterial;

            renderer.sharedMaterials = updated;
        }

        applied = true;
        UpdateProperties();
    }

    private void UpdateProperties()
    {
        if (!initialized || maskMaterial == null || fillMaterial == null)
            return;

        fillMaterial.SetColor("_OutlineColor", outlineColor);

        switch (outlineMode)
        {
            case Mode.OutlineAll:
                SetMode(CompareFunction.Always, CompareFunction.Always, outlineWidth);
                break;

            case Mode.OutlineVisible:
                SetMode(CompareFunction.Always, CompareFunction.LessEqual, outlineWidth);
                break;

            case Mode.OutlineHidden:
                SetMode(CompareFunction.Always, CompareFunction.Greater, outlineWidth);
                break;

            case Mode.OutlineAndSilhouette:
                SetMode(CompareFunction.LessEqual, CompareFunction.Always, outlineWidth);
                break;

            case Mode.SilhouetteOnly:
                SetMode(CompareFunction.LessEqual, CompareFunction.Greater, 0f);
                break;
        }
    }

    private void SetMode(CompareFunction mask, CompareFunction fill, float width)
    {
        maskMaterial.SetFloat("_ZTest", (float)mask);
        fillMaterial.SetFloat("_ZTest", (float)fill);
        fillMaterial.SetFloat("_OutlineWidth", width);
    }

    private void OnDisable()
    {
        if (!applied)
            return;

        foreach (var pair in originalMaterials)
        {
            if (pair.Key != null)
                pair.Key.sharedMaterials = pair.Value;
        }

        applied = false;
    }

    private void OnDestroy()
    {
        foreach (Mesh mesh in generatedMeshes)
        {
            if (mesh != null)
                Destroy(mesh);
        }

        if (maskMaterial != null)
            Destroy(maskMaterial);

        if (fillMaterial != null)
            Destroy(fillMaterial);
    }
}
