
using TextRPG.Utils;

namespace TextRPG.Models;

public class Consumable : Item
{
    #region 프로퍼티

    //HP 회복량
    public int HpAmount { get; private set; }
    public int MpAmount { get; private set; }

    #endregion

    #region 생성자
    public Consumable(
        string name, 
        string description, 
        int price, 
        int hpAmount = 0,
        int mpAmount = 0
        ): base(name, description, price, ItemType.Potion)
    {
        HpAmount = hpAmount;
        MpAmount = mpAmount;
    }

    #endregion

    #region 메서드

    //플레이어의 HP/MP회복 로직
    public override bool Use(Player player)
    {
        bool isUsed = false;
        //HP회복
        if (HpAmount > 0)
        {
            int healedHp = player.HealHp(HpAmount);
            if (healedHp > 0)
            {
                isUsed = true;
                Console.WriteLine($"[{Name}]사용! HP +{healedHp} 회복됨!");
                ConsoleUI.PressAnyKey();
            }
            else
            {
                Console.WriteLine("HP가 이미 최대치 입니다.");
                ConsoleUI.PressAnyKey();
            }
        }
        
        //MP충전
        if (MpAmount > 0)
        {
            int healedMp = player.HealMp(MpAmount);
            if (healedMp > 0)
            {
                isUsed = true;
                Console.WriteLine($"[{Name}]사용! MP +{healedMp} 충전됨!");
            }
            else
            {
                Console.WriteLine("MP가 이미 최대치 입니다.");
            }
        }

        return isUsed;
    }
    
    #endregion

    #region 포션 생성 메서드

    public static Consumable CreatePotion(string potionType) => potionType switch
    {
        "체력포션" => new Consumable("체력포션", "HP 50 회복", 50, 50),
        "대형체력포션" => new Consumable("대형체력포션", "HP 100 회복", 100, 100),
        "마나포션" => new Consumable("마나포션", "MP 30 회복", 50, 0, 30),
        "대형마나포션" => new Consumable("대형마나포션", "MP 60 회복", 100, 0, 60),
        _ => null!
    };
    
    
    #endregion
}