using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;

public static class BMFontToTMPImporter
{
    [MenuItem("Assets/Create TMP Font Asset From Selected .fnt")]
    public static void CreateFromSelectedFnt()
    {
        UnityEngine.Object selected = Selection.activeObject;
        if (selected == null)
        {
            Debug.LogError("Bitte zuerst eine .fnt-Datei im Project-Fenster auswählen.");
            return;
        }

        string fntAssetPath = AssetDatabase.GetAssetPath(selected);
        if (!fntAssetPath.EndsWith(".fnt", StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError("Die ausgewählte Datei ist keine .fnt-Datei.");
            return;
        }

        string fullFntPath = Path.GetFullPath(fntAssetPath);
        string folder = Path.GetDirectoryName(fntAssetPath)?.Replace("\\", "/") ?? "Assets";
        string[] lines = File.ReadAllLines(fullFntPath);

        string pageFile = null;
        int lineHeight = 192;
        int baseLine = 153;
        int scaleW = 1376;
        int scaleH = 2276;

        List<Glyph> glyphs = new List<Glyph>();
        List<TMP_Character> characters = new List<TMP_Character>();

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.StartsWith("common "))
            {
                lineHeight = GetInt(line, "lineHeight", lineHeight);
                baseLine = GetInt(line, "base", baseLine);
                scaleW = GetInt(line, "scaleW", scaleW);
                scaleH = GetInt(line, "scaleH", scaleH);
            }
            else if (line.StartsWith("page "))
            {
                Match m = Regex.Match(line, @"file=""([^""]+)""");
                if (m.Success) pageFile = m.Groups[1].Value;
            }
            else if (line.StartsWith("char "))
            {
                int id = GetInt(line, "id", -1);
                int x = GetInt(line, "x", 0);
                int y = GetInt(line, "y", 0);
                int w = GetInt(line, "width", 0);
                int h = GetInt(line, "height", 0);
                int xOffset = GetInt(line, "xoffset", 0);
                int yOffset = GetInt(line, "yoffset", 0);
                int xAdvance = GetInt(line, "xadvance", 0);

                if (id < 0) continue;

                // BMFont y=0 ist oben, Unity TextCore GlyphRect y=0 ist unten
                int unityY = scaleH - y - h;
                uint glyphIndex = (uint)glyphs.Count;

                GlyphRect rect = new GlyphRect(x, unityY, w, h);
                GlyphMetrics metrics = new GlyphMetrics(w, h, xOffset, baseLine - yOffset, xAdvance);
                Glyph g = new Glyph(glyphIndex, metrics, rect, 1.0f, 0);

                glyphs.Add(g);
                characters.Add(new TMP_Character((uint)id, g));
            }
        }

        if (string.IsNullOrEmpty(pageFile))
        {
            Debug.LogError("Kein 'page ... file=\"...\"' in der .fnt-Datei gefunden.");
            return;
        }

        string texPath = $"{folder}/{pageFile}";
        Texture2D atlasTex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (atlasTex == null)
        {
            Debug.LogError($"Atlas-Textur nicht gefunden unter: {texPath}");
            return;
        }

        TMP_FontAsset fontAsset = ScriptableObject.CreateInstance<TMP_FontAsset>();
        fontAsset.name = Path.GetFileNameWithoutExtension(fntAssetPath) + " TMP";
        fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;
        fontAsset.atlasTextures = new Texture2D[] { atlasTex };

        Shader tmpShader = Shader.Find("TextMeshPro/Bitmap");
        if (tmpShader == null) tmpShader = Shader.Find("TextMeshPro/Mobile/Bitmap");
        Material mat = new Material(tmpShader);
        mat.SetTexture(ShaderUtilities.ID_MainTex, atlasTex);
        mat.name = fontAsset.name + " Material";
        fontAsset.material = mat;

        FaceInfo faceInfo = fontAsset.faceInfo;
        faceInfo.familyName = fontAsset.name;
        faceInfo.pointSize = lineHeight;
        faceInfo.lineHeight = lineHeight;
        faceInfo.ascentLine = baseLine;
        faceInfo.baseline = 0;
        faceInfo.descentLine = -(lineHeight - baseLine);
        fontAsset.faceInfo = faceInfo;

        typeof(TMP_FontAsset)
            .GetField("m_GlyphTable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(fontAsset, glyphs);

        typeof(TMP_FontAsset)
            .GetField("m_CharacterTable", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(fontAsset, characters);

        SerializedObject so = new SerializedObject(fontAsset);
        SerializedProperty pW = so.FindProperty("m_AtlasWidth");
        SerializedProperty pH = so.FindProperty("m_AtlasHeight");
        SerializedProperty pPad = so.FindProperty("m_AtlasPadding");
        if (pW != null) pW.intValue = atlasTex.width;
        if (pH != null) pH.intValue = atlasTex.height;
        if (pPad != null) pPad.intValue = 0;
        so.ApplyModifiedProperties();

        string outAssetPath = $"{folder}/{fontAsset.name}.asset";
        AssetDatabase.CreateAsset(fontAsset, outAssetPath);
        AssetDatabase.AddObjectToAsset(mat, fontAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = fontAsset;
        Debug.Log($"TMP Font Asset erstellt: {outAssetPath}");
    }

    private static int GetInt(string line, string key, int fallback)
    {
        Match m = Regex.Match(line, $@"\b{key}=(-?\d+)");
        return m.Success && int.TryParse(m.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int val)
            ? val
            : fallback;
    }
}