using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FilePaths
{
    public static readonly string root = $"{Application.dataPath}/gameData/";
    private const string HOME_SYMBOL = "~/";

    //RuntimePath
    public static readonly string gameSave = runtimePath + "SaveFiles/";

    //Resource Paths
    //Prefabs
    public static readonly string resources_prefabs = "Prefabs/";
    public static readonly string resources_prefabs_items = $"{resources_prefabs}Items/";

    //Graphics
    public static readonly string resources_graphics = "Graphics/";
    public static readonly string resources_graphics_BGImages = $"{resources_graphics}/BG Images/";
    public static readonly string resources_graphics_BGVideos = $"{resources_graphics}/BG Videos/";
    public static readonly string resources_graphics_BlendTexture = $"{resources_graphics}/Transition Effects/";

    //Font
    public static readonly string resources_fonts = "Fonts/";

    //Audio
    public static readonly string resources_audio = "Audio/";
    public static readonly string resources_sfx = $"{resources_audio}/SFX/";
    public static readonly string resources_voices = $"{resources_audio}/Voices/";
    public static readonly string resources_music = $"{resources_audio}/Music/";
    public static readonly string resources_ambience = $"{resources_audio}/Ambience/";

    //Scenes
    public static readonly string resources_scenes = "Scenes/";

    public static string GetPathToResource(string defaultPath, string graphicName)
    {
        if(graphicName.StartsWith(HOME_SYMBOL))
            return graphicName.Substring(HOME_SYMBOL.Length);
            
        return defaultPath + graphicName;
    }

    public static string runtimePath
    {
        get
        {
            #if UNITY_EDITOR
                return "Assets/appdata/";
            #else
                return Application.persistentDataPath + "/appdata/";
            #endif
        }
    }
}
