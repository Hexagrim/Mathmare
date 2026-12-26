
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
        set
        {
            outlineMode = value;
            needsUpdate = true;
        }
    }

    public Color OutlineColor
    {
        get => outlineColor;
        set
        {
            outlineColor = value;
            needsUpdate = true;
        }
    }

    public float OutlineWidth
    {
        get => outlineWidth;
        set
        {
            outlineWidth = value;
            needsUpdate = true;
        }
    }

    private Renderer[] renderers;

    private Material outlineMaskMaterial;
    private Material outlineFillMaterial;

    private readonly Dictionary<Renderer, Material[]> originalMaterials = new();
    private readonly List<Mesh> createdMeshes = new();

    private bool needsUpdate;
    private bool initialized;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);

        outlineMaskMaterial = Instantiate(
            Resources.Load<Material>("Materials/OutlineMask")
        );

        outlineFillMaterial = Instantiate(
            Resources.Load<Material>("Materials/OutlineFill")
        );

        if (outlineMaskMaterial == null || outlineFillMaterial == null)
        {
            Debug.LogError("QuickOutline: Missing OutlineMask or OutlineFill material in Resources/Materials.", this);
            enabled = false;
            return;
        }

        outlineMaskMaterial.name = "OutlineMask (Instance)";
        outlineFillMaterial.name = "OutlineFill (Instance)";

        CacheOriginalMaterials();
        PrepareMeshes();

        initialized = true;
        needsUpdate = true;
    }

    private void CacheOriginalMaterials()
    {
        foreach (Renderer renderer in renderers)
        {
            originalMaterials[renderer] = renderer.sharedMaterials;
        }
    }

    private void PrepareMeshes()
    {
        foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>(true))
        {
            if (filter.sharedMesh == null)
                continue;

            Mesh mesh = Instantiate(filter.sharedMesh);
            mesh.name = filter.sharedMesh.name + " (Outline Instance)";

            filter.sharedMesh = mesh;
            createdMeshes.Add(mesh);

            if (mesh.normals == null || mesh.normals.Length != mesh.vertexCount)
                mesh.RecalculateNormals();

            mesh.SetUVs(3, SmoothNormals(mesh));
            CombineSubmeshes(mesh, filter.GetComponent<Renderer>());
        }

        foreach (SkinnedMeshRenderer renderer in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (renderer.sharedMesh == null)
                continue;

            Mesh mesh = Instantiate(renderer.sharedMesh);
            mesh.name = renderer.sharedMesh.name + " (Outline Instance)";

            renderer.sharedMesh = mesh;
            createdMeshes.Add(mesh);

            mesh.uv4 = new Vector2[mesh.vertexCount];

            CombineSubmeshes(mesh, renderer);
        }
    }

    private List<Vector3> SmoothNormals(Mesh mesh)
    {
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;

        Dictionary<Vector3, List<int>> groups = new();

        for (int i = 0; i < vertices.Length; i++)
        {
            if (!groups.TryGetValue(vertices[i], out List<int> indices))
            {
                indices = new List<int>();
                groups.Add(vertices[i], indices);
            }

            indices.Add(i);
        }

        Vector3[] smoothNormals = new Vector3[vertices.Length];

        Array.Copy(normals, smoothNormals, normals.Length);

        foreach (var group in groups.Values)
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

        int originalSubmeshes = mesh.subMeshCount;

        int[] triangles = mesh.triangles;

        mesh.subMeshCount = originalSubmeshes + 1;
        mesh.SetTriangles(triangles, originalSubmeshes, false);
    }

    private void OnEnable()
    {
        if (!initialized)
            return;

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null)
                continue;

            Material[] materials = renderer.sharedMaterials;

            if (materials.Length >= 2 &&
                materials[materials.Length - 2] == outlineMaskMaterial &&
                materials[materials.Length - 1] == outlineFillMaterial)
                continue;

            Material[] newMaterials = new Material[materials.Length + 2];

            Array.Copy(materials, newMaterials, materials.Length);

            newMaterials[newMaterials.Length - 2] = outlineMaskMaterial;
            newMaterials[newMaterials.Length - 1] = outlineFillMaterial;

            renderer.sharedMaterials = newMaterials;
        }

        needsUpdate = true;
    }

    private void Update()
    {
        if (!needsUpdate)
            return;

        needsUpdate = false;
        UpdateMaterialProperties();
    }

    private void UpdateMaterialProperties()
    {
        outlineFillMaterial.SetColor("_OutlineColor", outlineColor);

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
        outlineMaskMaterial.SetFloat("_ZTest", (float)mask);
        outlineFillMaterial.SetFloat("_ZTest", (float)fill);
        outlineFillMaterial.SetFloat("_OutlineWidth", width);
    }

    private void OnDisable()
    {
        if (!initialized)
            return;

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || !originalMaterials.ContainsKey(renderer))
                continue;

            renderer.sharedMaterials = originalMaterials[renderer];
        }
    }

    private void OnDestroy()
    {
        if (outlineMaskMaterial != null)
            Destroy(outlineMaskMaterial);

        if (outlineFillMaterial != null)
            Destroy(outlineFillMaterial);

        foreach (Mesh mesh in createdMeshes)
        {
            if (mesh != null)
                Destroy(mesh);
        }

        createdMeshes.Clear();
    }

    private void OnValidate()
    {
        needsUpdate = true;
    }
}
