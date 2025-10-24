using UnityEngine;
using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// LayerMask처럼 동작하는 TagMask
/// </summary>
[Serializable]
public struct TagMask
{
    [SerializeField]
    private int maskValue;

    public TagMask(int value)
    {
        maskValue = value;
    }

    public int value => maskValue;

    /// <summary>
    /// 특정 태그가 마스크에 포함되어 있는지 확인
    /// </summary>
    public bool HasTag(string tag)
    {
        string[] allTags = UnityEditorInternal.InternalEditorUtility.tags;
        int tagIndex = Array.IndexOf(allTags, tag);

        if (tagIndex < 0)
            return false;

        return (maskValue & (1 << tagIndex)) != 0;
    }

    /// <summary>
    /// GameObject의 태그가 마스크에 포함되어 있는지 확인
    /// </summary>
    public bool HasTag(GameObject obj)
    {
        return HasTag(obj.tag);
    }

    /// <summary>
    /// 선택된 모든 태그 가져오기
    /// </summary>
    public string[] GetSelectedTags()
    {
        string[] allTags = UnityEditorInternal.InternalEditorUtility.tags;
        List<string> selectedTags = new List<string>();

        for (int i = 0; i < allTags.Length; i++)
        {
            if ((maskValue & (1 << i)) != 0)
            {
                selectedTags.Add(allTags[i]);
            }
        }

        return selectedTags.ToArray();
    }

    /// <summary>
    /// 태그 이름들로 마스크 생성 (LayerMask.GetMask와 유사)
    /// </summary>
    public static TagMask GetMask(params string[] tagNames)
    {
        string[] allTags = UnityEditorInternal.InternalEditorUtility.tags;
        int mask = 0;

        foreach (string tagName in tagNames)
        {
            int index = Array.IndexOf(allTags, tagName);
            if (index >= 0)
            {
                mask |= (1 << index);
            }
        }

        return new TagMask(mask);
    }

    /// <summary>
    /// Everything (모든 태그 선택)
    /// </summary>
    public static TagMask Everything()
    {
        string[] allTags = UnityEditorInternal.InternalEditorUtility.tags;
        int mask = 0;
        for (int i = 0; i < allTags.Length; i++)
        {
            mask |= (1 << i);
        }
        return new TagMask(mask);
    }

    /// <summary>
    /// Nothing (아무것도 선택 안함)
    /// </summary>
    public static TagMask Nothing()
    {
        return new TagMask(0);
    }

    public static implicit operator int(TagMask mask) => mask.maskValue;
    public static implicit operator TagMask(int value) => new TagMask(value);
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(TagMask))]
public class TagMaskPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty maskValueProp = property.FindPropertyRelative("maskValue");
        string[] allTags = UnityEditorInternal.InternalEditorUtility.tags;

        // LayerMask처럼 MaskField 사용
        int newMaskValue = EditorGUI.MaskField(position, label, maskValueProp.intValue, allTags);
        maskValueProp.intValue = newMaskValue;

        EditorGUI.EndProperty();
    }
#endif
}