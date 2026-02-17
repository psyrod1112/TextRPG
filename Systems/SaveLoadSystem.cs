
using System;
using TextRPG.Models;
using System.Text.Encodings.Web;
using System.Text.Json;
using TextRPG.Data;

namespace TextRPG.Systems;

public class SaveLoadSystem
{
    //저장 경로 및 파일명
    public const string SaveFilePath = "savegame.json";
    
    //JSON 직렬화 옵션
    //직렬화 의미: 객체 -> 문자열
    private static readonly JsonSerializerOptions jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping //한글 지원
    };

    #region 저장 기능

    public static bool SaveGame(Player player, InventorySystem inventory)
    {
        try
        {
            //1. 게임 객체 (클래스) -> DTO(Data Transfer Object)변환
            GameSaveData saveData = new GameSaveData();
            saveData.playerData = ConvertToPlayerData(player);
            saveData.itemData = ConvertToItemData(inventory);
            
            //2. DTO 객체 -> JSON문자열로 반환
            string jsonString = JsonSerializer.Serialize(saveData, jsonOptions);
            
            //3. JSON 문자열 -> 파일로 변환
            File.WriteAllText(SaveFilePath, jsonString);

            return true;

        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return false;
        }
    }
    
    //Player -> PlayerData로 변환
    public static PlayerData ConvertToPlayerData(Player player)
    {
        PlayerData playerData = new PlayerData();
        playerData.Name = player.Name;
        playerData.Job =  player.Job.ToString();
        
        playerData.Level = player.Level;
        playerData.CurrentHp = player.CurrentHp;
        playerData.MaxHp = player.MaxHp;
        playerData.CurrentMp = player.CurrentMp;
        playerData.MaxMp = player.MaxMp;
        playerData.AttackPower = player.AttackPower;
        playerData.Defense = player.Defense;
        playerData.Gold = player.Gold;
        playerData.EquipedWeaponName = player.EquipedWeapon.Name;
        playerData.EquipedArmorName = player.EquipedArmor.Name;
        return playerData;
    }
    
    //Inventory -> ItemData로 변환
    public static List<ItemData> ConvertToItemData(InventorySystem inventory)
    {
        var itemDataList = new List<ItemData>();
        for (int i = 1; i <= inventory.Count; i++)
        {
            var item = inventory.GetItem(i);
            if (item == null) continue;
            var itemData = new ItemData();
            itemData.Name = item.Name ?? "None";
            if (item is Equipment equipment)
            {
                itemData.ItemType = "Equipment";
                itemData.Slot = equipment.Slot.ToString();
            }
            else if (item is Consumable consumable)
            {
                itemData.ItemType = "Consumable";
            }
            
            itemDataList.Add(itemData);
        }
        return itemDataList;
    }


    #endregion
    
}

