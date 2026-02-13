using TextRPG.Models;

public class Enemy : Character
{
    #region 프로퍼티
    
    public int GoldReward { get; private set; }

    #endregion

    #region 생성자
    public Enemy(String name, int maxHp, int maxMp, int attackPower, int defense, int level, int goldReward) :
        base(name, maxHp, maxMp, attackPower, defense, level)
    {
        GoldReward = goldReward;
    }
    
    #endregion

    #region 메서드

    //적 생성 메서드 (레벨에 따른 난이도 조절)
    public static Enemy CreateEnemy(int playerLevel)
    {
        //난수 생성기
        Random random = new Random();
        //적 캐릭터의 레벨(플레이어 레벨 +-1)
        int enemyLevel = Math.Max(1, random.Next(-1, 2) + playerLevel);
        //적 캐릭터 종류
        string[] enemyTypes = { "고블린", "오크", "트롤" };
        string enemyName = enemyTypes[random.Next(0, 3)];
        //적 캐릭터 스텟 (레벨 비례)
        
        int maxHp = 50 + (enemyLevel - 1) * 20;
        int maxMp = 20 + (enemyLevel - 1) * 10;
        int attackPower = 20 + (enemyLevel - 1) * 5;
        int defense = 5 + (enemyLevel - 1) * 3;
        int goldReward = 20 + (enemyLevel - 1) * 10;

        return new Enemy($"Lv.{enemyLevel} {enemyName}", maxHp, maxMp, attackPower, defense, enemyLevel, goldReward);
        
    }
    
    //기본 공격 메소드 (override) Enemy -> Player
    public override int Attack(Character target)
    {
        
        //랜덤 공격력 부여
        //일반공격(70%) / 강한공격(30%)
        Random random = new Random();
        int attackPower;
        //일반 공격
        if (random.NextDouble() < 0.7)
        {
            attackPower = target.TakeDamage(AttackPower);
        }
        //강한 공격(1.5배 데미지)
        else
        {
            Console.WriteLine($"{Name}의 강한 공격!!!!!");
            attackPower = (int)(target.TakeDamage(AttackPower) * 1.5);
        }

        return attackPower;
    }
    
    
    #endregion
    
    
    
    
    //적 캐릭터 정보 출력
    public override void DisplayInfo()
    {
        //base.DisplayInfo();
        Console.WriteLine($"==== {Name} 정보 ====");
        Console.WriteLine($"HP: {CurrentHp}/{MaxHp}");
        Console.WriteLine($"MP: {CurrentMp}/{MaxMp}");
        Console.WriteLine($"Attack: {AttackPower}");
        Console.WriteLine($"Defense: {Defense}");
        Console.WriteLine($"Gold Reward: {GoldReward}");
        
    }
    
}