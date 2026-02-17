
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
        playerData.EquipedWeaponName = player.EquipedWeapon?.Name;
        playerData.EquipedArmorName = player.EquipedArmor?.Name;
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
            else if (item is Consumable)
            {
                itemData.ItemType = "Consumable";
            }
            
            itemDataList.Add(itemData);
        }
        return itemDataList;
    }


    #endregion

    #region 불러오기

    //저장 파일 여부 확인
    public static bool IsSaveFileExist()
    {
        return File.Exists(SaveFilePath);
    }
    
    public static GameSaveData? LoadGame()
    {
        try
        {
            //1. JSON파일에서 문자열 읽기
            string jsonString = File.ReadAllText(SaveFilePath);
            
            //2. JSON 문자열 -> DTO 변환
            var saveData = JsonSerializer.Deserialize<GameSaveData>(jsonString, jsonOptions);
            Console.WriteLine("\n게임 데이터가 로드되었습니다!");
            return saveData;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }
    
    //playerData DTO를 Player 클래스로 변환 메서드
    public static Player? LoadPlayer(GameSaveData saveData)
    {
        //JobType : 문자열 -> enum
        JobTypes job = Enum.Parse<JobTypes>(saveData.playerData.Job);
        // Player객체 생성
        Player loadedPlayer = new Player(saveData.playerData.Name, job);
        
        // 스텟 설정
        loadedPlayer.CurrentHp = saveData.playerData.CurrentHp;
        loadedPlayer.CurrentMp = saveData.playerData.CurrentMp;
        loadedPlayer.AttackPower = saveData.playerData.AttackPower;
        loadedPlayer.Defense = saveData.playerData.Defense;
        loadedPlayer.Gold =  saveData.playerData.Gold;
        loadedPlayer.Level = saveData.playerData.Level;
        
        //loadedPlayer.EquipedWeapon = Equipment
        
        return loadedPlayer;
    }
    
    //ItemData DTO를 Inventory 클래스로 변환 메서드
    public static InventorySystem LoadInventory(List<ItemData> itemDataList, Player player)
    {
        var inventory = new InventorySystem();
        foreach (var itemData in itemDataList)
        {
            Item? item = null;
            if (itemData.ItemType == "Equipment")
            {
                //장착 슬롯 확인
                var slot = Enum.Parse<EquipmentSlot>(itemData.Slot);
                if (slot == EquipmentSlot.Weapon)
                {
                    item = Equipment.CreateWeapon(itemData.Name);
                }
                else if (slot == EquipmentSlot.Armor)
                {
                    item = Equipment.CreateArmor(itemData.Name);
                }
            }
            else if (itemData.ItemType == "Consumable")
            {
                item = Consumable.CreatePotion(itemData.Name);
            }
            if (item != null)
                inventory.AddItem(item);
        }
        return  inventory;
    }
    //저장된 장착 아이템 복원 메서드 (무기/ 방어구)
    public static void LoadEquipedItems(Player player, PlayerData data, InventorySystem inventory)
    {
        //무기 장착 복원
        if (!string.IsNullOrEmpty(data.EquipedWeaponName))
        {
            for (int i = 1; i <= inventory.Count; i++)
            {
                var item = inventory.GetItem(i);
                if (item is Equipment equipment && equipment.Slot == EquipmentSlot.Weapon &&
                    equipment.Name == data.EquipedWeaponName)
                {
                    player.EquipItem(equipment);
                    break;
                }
            }
        }
        //방어구 장착 복원
        if (!string.IsNullOrEmpty(data.EquipedArmorName))
        {
            for (int i = 1; i <= inventory.Count; i++)
            {
                var item = inventory.GetItem(i);
                if (item is Equipment equipment && equipment.Slot == EquipmentSlot.Armor &&
                    equipment.Name == data.EquipedArmorName)
                {
                    player.EquipItem(equipment);
                    break;
                }
            }
        }
    }
    //아이템 생성 -> Inventory 추가
    

    #endregion
    
}

