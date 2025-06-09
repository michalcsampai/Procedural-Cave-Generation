using System;
using System.Collections;
using System.Collections.Generic;
using Godot;
using System.IO;


public class Item
{
    public int id;
    public string name;

    public PackedScene sceneItem;

    public Vector2I localPosition;

    private string path;

    public Item(int i, string newName, string itemPath)
    {
        id = i;
        name = newName;
        sceneItem = GD.Load<PackedScene>(itemPath);
        path = itemPath;
        localPosition = Vector2I.Zero;
    }

    public Item Clone()
    {
        return new Item(this.id, this.name, this.path); 
    }
}


public static class ItemManager
{
    public static Dictionary<int, Item> itemsId = new Dictionary<int, Item>();
    public static Dictionary<string, Item> itemsName = new Dictionary<string, Item>();

    static ItemManager()
    {
        LoadItemsFromDirectory("res://Scenes/MapComponents/");
    }

    private static void LoadItemsFromDirectory(string basePath)
    {
        var dir = DirAccess.Open(basePath);
        if (dir == null)
        {
            GD.PrintErr($"Failed to open directory: {basePath}");
            return;
        }

        var subfolders = dir.GetDirectories();
        for (int folderIndex = 0; folderIndex < subfolders.Length; folderIndex++)
        {
            string subfolder = subfolders[folderIndex];
            string subfolderPath = $"{basePath}{subfolder}/";
            var subDir = DirAccess.Open(subfolderPath);
            if (subDir == null)
            {
                GD.PrintErr($"Failed to open subdirectory: {subfolderPath}");
                continue;
            }

            var files = subDir.GetFiles();
            for (int fileIndex = 0; fileIndex < files.Length; fileIndex++)
            {
                string file = files[fileIndex];
                if (!file.EndsWith(".tscn"))
                    continue;

                int id = folderIndex * 100 + fileIndex;
                string name = Path.GetFileNameWithoutExtension(file);
                string fullPath = $"{subfolderPath}{file}";

                try
                {
                    var item = new Item(id, name, fullPath);
                    itemsId[id] = item;
                    itemsName[name] = item;
                }
                catch (Exception e)
                {
                    GD.PrintErr($"Error loading item from {fullPath}: {e.Message}");
                }
            }
        }
    }

    public static PackedScene GetItemByID(int id)
    {
        return itemsId.ContainsKey(id) ? itemsId[id].sceneItem : null;
    }

    public static PackedScene GetItemByName(string name)
    {
        return itemsName.ContainsKey(name) ? itemsName[name].sceneItem : null;
    }

    public static int GetItemIdByName(string name)
    {
        return itemsName.ContainsKey(name) ? itemsName[name].id : -1;
    }
}