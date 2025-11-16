using System.Collections.Generic;
using Godot;

public static class MainComponent
{
    public const string ContentDir = "res://Content/";
    
    public const float ZoneRatio = 0.1f;
    public const float Speed = 250f;
    public const float Scale = 1.2f;

    public static Vector2 WindowSize;
    public static Vector2 MousePosition;

    public static List<RoomTexture> RoomTextures = new List<RoomTexture>();
    public static TextureRect Container;
    public static Node2D ButtonManager;
}