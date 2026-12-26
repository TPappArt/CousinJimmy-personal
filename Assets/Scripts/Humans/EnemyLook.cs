using UnityEngine;

/// <summary>Hats and vests: they show how tough an enemy is, and Jimmy has a few of his own.</summary>
public static class EnemyLook
{
    public const string Head = "mixamorig:Head", Chest = "mixamorig:Spine2";

    // The models are made for a man of 1.84 metres, see Tools/Models/trailer.py.
    private const float size = 1.25f;

    /// <summary>
    /// Hangs a model on a bone. It takes the pose of the prefab, in which everybody stands
    /// straight, because by now he may be leaning. A new hat takes the old one off.
    /// </summary>
    public static GameObject Wear(Transform person, string model, string boneName, bool isHat = true)
    {
        Transform bone = ModelLibrary.FindDeep(person, boneName);
        Transform straight = Resources.Load<GameObject>("Pieces/Enemy").transform;
        Transform straightBone = ModelLibrary.FindDeep(straight, boneName);

        if (bone == null || straightBone == null)
            return null;

        if (boneName == Head && isHat)
        {
            foreach (string name in new[] { "Hat_01", "Hat_02", "Hat_03", "Hair" })
            {
                Transform old = ModelLibrary.FindDeep(person, name);

                if (old != null)
                    old.gameObject.SetActive(false);
            }
        }

        GameObject prop = ModelLibrary.Prop(model, bone);
        prop.transform.localRotation = Quaternion.Inverse(straightBone.rotation) * straight.rotation;
        prop.transform.localScale = Vector3.one * size;
        return prop;
    }
}
