using System;
using TextRPG.Models;
using TextRPG.Utils;

namespace TextRPG.Systems;

//[상점시스템]
//메뉴선택 (구매/판매/취소)
public class ShopSystem
{
    #region 프로퍼티

    //파매중인 아이템 목록
    private List<Item>? ShopItems;

    #endregion

    #region 생성자

    public ShopSystem()
    {
        ShopItems = new List<Item>();
        //아이템 초기화
        InitShop();
    }
    
    #endregion

    #region 초기화 메서드

    private void InitShop()
    {
        //무기
        //Console.WriteLine("=========== 무기 ===========");
        ShopItems.Add(Equipment.CreateWeapon("목검"));
        ShopItems.Add(Equipment.CreateWeapon("철검"));
        ShopItems.Add(Equipment.CreateWeapon("전설검"));
        //방어구
        //Console.WriteLine("=========== 방어구 ===========");
        ShopItems.Add(Equipment.CreateArmor("천갑옷"));
        ShopItems.Add(Equipment.CreateArmor("스틸갑옷"));
        ShopItems.Add(Equipment.CreateArmor("전설갑옷"));
        // Console.WriteLine("=========== 포션 ===========");
        //포션
        ShopItems.Add(Consumable.CreatePotion("체력포션"));
        ShopItems.Add(Consumable.CreatePotion("대형체력포션"));
        ShopItems.Add(Consumable.CreatePotion("마나포션"));
        ShopItems.Add(Consumable.CreatePotion("대형마나포션"));

    }

    #endregion

    #region 상점 메뉴

    //메뉴 표시
    public void ShowShopMenu(Player player, InventorySystem inventory)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║             상  점              ║");
            Console.WriteLine("╚════════════════════════════════╝\n");  
            Console.WriteLine($"\n보유 골드: {player.Gold}골드");
            
            Console.WriteLine("\n1. 아이템 구매");
            Console.WriteLine("2. 아이템 판매");
            Console.WriteLine("0. 나가기");
            Console.Write("\n선택: ");
            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    //구매 메서드
                    BuyItem(player, inventory);
                    break;
                case "2":
                    //TODO: 판매 메서드
                case "0":
                    Console.WriteLine("\n상점을 나갑니다.");
                    return;
                default:
                    Console.WriteLine("\n잘못된 선택입니다...");
                    break;
            }

        }
    }

    private void DisplayShopItems()
    {
        //구매 가능 아이템 목록
        Console.Clear();
        Console.WriteLine($"\n[구매 가능한 아이템]");
        
        Console.WriteLine("=========== 무기 ===========");
        Console.Write("[1]");
        ShopItems[0].DisplayInfo();
        Console.Write("[2]");
        ShopItems[1].DisplayInfo();
        Console.Write("[3]");
        ShopItems[2].DisplayInfo();
        
        Console.WriteLine("=========== 방어구 ===========");
        Console.Write("[4]");
        ShopItems[3].DisplayInfo();
        Console.Write("[5]");
        ShopItems[4].DisplayInfo();
        Console.Write("[6]");
        ShopItems[5].DisplayInfo();
        
        Console.WriteLine("=========== 포션 ===========");
        Console.Write("[7]");
        ShopItems[6].DisplayInfo();
        Console.Write("[8]");
        ShopItems[7].DisplayInfo();
        Console.Write("[9]");
        ShopItems[8].DisplayInfo();
        Console.Write("[10]");
        ShopItems[9].DisplayInfo();
    }
    #endregion

    #region 구매 메서드

    private void BuyItem(Player player, InventorySystem inventory)
    {
        DisplayShopItems();
        Console.Write("\n구매할 아이템 번호를 선택하세요. (0:취소) :");
        if (int.TryParse(Console.ReadLine(), out var index))
        {
            Item selectedItem = ShopItems[index - 1];
            //골드가 충분한지 확인
            if (selectedItem.Price <= player.Gold)
            {
                Console.Write($"[{selectedItem.Name}]을 {selectedItem.Price}골드로 구매하시겠습니까? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    //골드 차감
                    player.SpendGold(selectedItem.Price);
                    //구매한 아이템의 인스턴스 생성(복제)
                    DuplicateItem(selectedItem);
                    //아이템 장착 또는 인벤토리 추가
                    inventory.AddItem(selectedItem);
                    if (selectedItem is Equipment)
                    {
                        Console.WriteLine($"[{selectedItem.Name}]을 장착하시겠습니까? (y/n): ");
                        if (Console.ReadLine().ToLower() == "y")
                        {
                            if (selectedItem is Equipment equipment)
                            {
                                switch (equipment.Slot)
                                {
                                    case EquipmentSlot.Weapon:
                                        player.EquipItem(equipment);
                                        break;
                                    case EquipmentSlot.Armor:
                                        player.EquipItem(equipment);
                                        break;
                                }
                            }
                        }
                    }
                    
                    
                    Console.WriteLine($"[{selectedItem.Name}]을 구매했습니다.");
                    ConsoleUI.PressAnyKey();
                }
                
            }
            else
            {
                Console.WriteLine("\n골드가 부족합니다.");
                ConsoleUI.PressAnyKey();
            }
        }

    }

    #endregion

    #region 아이템 복제 메서드

    private Item? DuplicateItem(Item item) => item switch
    {
        Equipment equipment => new Equipment(
            item.Name,
            item.Description,
            item.Price,
            equipment.Slot),

        Consumable consumable => new Consumable(
            item.Name,
            item.Description,
            item.Price,
            consumable.HpAmount,
            consumable.MpAmount),
        _ => null!

    };

    #endregion

    #region 아이템 판매

    private void SellItem(Player player, InventorySystem inventory)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("\n판매할 아이템이 없습니다.");
            return;
        }
        inventory.DisplayInventory();
        Console.Write("\n판매할 아이템 번호를 입력하세요. (0:취소) : ");
        if (int.TryParse(Console.ReadLine(), out var index) && index > 0 && index <= inventory.Count)
        {
            //인벤토리에서 아이템 추출
            Item? sellItem = inventory.GetItem(index);
            if (sellItem != null)
            {
                //판매 가격 할인(구매가의 50%)
                int sellPrice = (int)(sellItem.Price * 0.5);
                Console.Write($"[{sellItem.Name}]을 {sellPrice}골드에 판매하시겠습니까? (y/n):");
                if (Console.ReadLine().ToLower() == "y")
                {
                    //아이템 인벤토리에서 제거 및 골드 증가
                    inventory.RemoveItem(sellItem);
                    player.SpendGold(sellPrice);
                    
                    //장착 해제
                    if (sellItem is Equipment equipment)
                    {
                        switch (equipment.Slot)
                        {
                            case EquipmentSlot.Weapon:
                                player.UnEquipItem(EquipmentSlot.Weapon);
                                break;
                            case EquipmentSlot.Armor:
                                player.UnEquipItem(EquipmentSlot.Armor);
                                break;
                        }
                        
                    }
                    
                    Console.WriteLine($"[{sellItem.Name}]을 판매했습니다.");
                    ConsoleUI.PressAnyKey();
                    
                }
            }
            
        }
    }

    #endregion
}