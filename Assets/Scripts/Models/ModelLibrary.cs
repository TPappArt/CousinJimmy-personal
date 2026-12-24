using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Loads the models in Resources/Models. They are written by the Python scripts in
/// Tools/Models; kit.py describes the file format.
/// </summary>
public static class ModelLibrary
{
    private class Model
    {
        public Mesh Mesh;
        public Material[] Materials;
        public string[] Bones;
    }

    private static readonly Dictionary<string, Model> models = new Dictionary<string, Model>();
    private static readonly Dictionary<Color32, Material> materials = new Dictionary<Color32, Material>();
    private static readonly Dictionary<Color32, Material> glowing = new Dictionary<Color32, Material>();

    /// <summary>A material in the style of the game, shared by everything of the same colour.</summary>
    public static Material Paint(Color32 color)
    {
        Material material;

        if (!materials.TryGetValue(color, out material) || material == null)
        {
            material = new Material(Resources.Load<Material>("Models/Paint"));
            material.SetColor("_BaseColor", color);
            materials[color] = material;
        }

        return material;
    }

    /// <summary>A colour that light and shadow do not change: lamps, neon and fire.</summary>
    public static Material Glow(Color32 color)
    {
        Material material;

        if (!glowing.TryGetValue(color, out material) || material == null)
        {
            material = new Material(Resources.Load<Material>("Models/Glow"));
            material.SetColor("_BaseColor", color);
            glowing[color] = material;
        }

        return material;
    }

    public static Color32 ParseColor(string html)
    {
        Color color;
        ColorUtility.TryParseHtmlString(html, out color);
        return color;
    }

    /// <summary>Puts a prop from Resources/Models/Props into the scene. It only looks: no collider.</summary>
    public static GameObject Prop(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Model model = Load("Props/" + name);

        if (model != null)
        {
            obj.AddComponent<MeshFilter>().sharedMesh = model.Mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterials = model.Materials;
        }

        return obj;
    }

    /// <summary>A plain box, standing on its position.</summary>
    public static GameObject Box(Transform parent, Vector3 position, Vector3 size, Color32 color, bool solid)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position + Vector3.up * size.y / 2f;
        box.transform.localScale = size;
        box.GetComponent<MeshRenderer>().sharedMaterial = Paint(color);

        if (!solid)
            Object.DestroyImmediate(box.GetComponent<Collider>());

        return box;
    }

    public static Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;

            Transform found = FindDeep(child, name);

            if (found != null)
                return found;
        }

        return null;
    }

    private static Model Load(string path)
    {
        Model model;

        if (models.TryGetValue(path, out model) && model.Mesh != null)
            return model;

        TextAsset file = Resources.Load<TextAsset>("Models/" + path);

        if (file == null)
        {
            Debug.LogError("Missing model: " + path);
            return null;
        }

        using (BinaryReader reader = new BinaryReader(new MemoryStream(file.bytes)))
            model = Read(reader, path);

        Resources.UnloadAsset(file);
        models[path] = model;
        return model;
    }

    private static Model Read(BinaryReader reader, string name)
    {
        if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "EHM1")
            throw new InvalidDataException("Not a model file: " + name);

        Model model = new Model { Bones = new string[reader.ReadByte()] };

        for (int i = 0; i < model.Bones.Length; ++i)
            model.Bones[i] = Encoding.ASCII.GetString(reader.ReadBytes(reader.ReadByte()));

        int parts = reader.ReadByte();
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<BoneWeight> weights = new List<BoneWeight>();
        List<int[]> triangles = new List<int[]>();
        model.Materials = new Material[parts];

        for (int part = 0; part < parts; ++part)
        {
            byte[] color = reader.ReadBytes(4);
            Color32 paint = new Color32(color[0], color[1], color[2], 255);
            model.Materials[part] = color[3] == 1 ? Glow(paint) : Paint(paint);

            int first = vertices.Count;
            int vertexCount = reader.ReadUInt16();
            int[] indices = new int[reader.ReadInt32()];

            for (int i = 0; i < vertexCount; ++i)
                vertices.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));

            for (int i = 0; i < vertexCount; ++i)
                normals.Add(new Vector3(reader.ReadSByte(), reader.ReadSByte(), reader.ReadSByte()).normalized);

            for (int i = 0; i < vertexCount && model.Bones.Length > 0; ++i)
            {
                BoneWeight weight = new BoneWeight { boneIndex0 = reader.ReadByte(), boneIndex1 = reader.ReadByte() };
                weight.weight0 = reader.ReadByte() / 255f;
                weight.weight1 = 1f - weight.weight0;
                weights.Add(weight);
            }

            for (int i = 0; i < indices.Length; ++i)
                indices[i] = first + reader.ReadUInt16();

            triangles.Add(indices);
        }

        model.Mesh = new Mesh { name = name };
        model.Mesh.SetVertices(vertices);
        model.Mesh.SetNormals(normals);
        model.Mesh.subMeshCount = parts;

        for (int part = 0; part < parts; ++part)
            model.Mesh.SetTriangles(triangles[part], part);

        if (weights.Count > 0)
            model.Mesh.boneWeights = weights.ToArray();

        return model;
    }
}
