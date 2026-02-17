namespace TextRPG.Models;

public class Player : Character
{
    #region 프로퍼티

    public JobTypes Job { get; private set; }
    public int Gold { get; private set; }
    
    //장착 무기
    public Equipment? EquipedWeapon  { get; private set; }
    
    //장착 방어구
    public Equipment? EquipedArmor  { get; private set; }
    
    #endregion

    #region 생성자

    public Player(string name, JobTypes job) : base(
        name: name,
        maxHp: GetInitHp(job),
        maxMp: GetInitMp(job),
        attackPower: GetInitAttack(job),
        defense: GetInitDefense(job),
        level: 1
    )
    {
        Job = job;
        Gold = 1000; //초기 골드 설정
    }

    #endregion

    #region 직업별 초기 스텟

    private static int GetInitHp(JobTypes job)
    {
        switch (job)
        {
            case JobTypes.Warrior:
                return 150;
            case JobTypes.Archer:
                return 100;
            case JobTypes.Wizard:
                return 80;
            default:
                return 100;
        }
    }
    
    private static int GetInitMp(JobTypes job)
    {
        switch (job)
        {
            case JobTypes.Warrior:
                return 30;
            case JobTypes.Archer:
                return 50;
            case JobTypes.Wizard:
                return 100;
            default:
                return 30;
        }
    }

    private static int GetInitAttack(JobTypes job) =>
        job switch
        {
            JobTypes.Warrior => 20,
            JobTypes.Archer => 30,
            JobTypes.Wizard => 40,
            _ => 20
        };

    private static int GetInitDefense(JobTypes job) =>
        job switch
        {
            JobTypes.Warrior => 15,
            JobTypes.Archer => 10,
            JobTypes.Wizard => 5,
            _ => 10
        };

    #endregion
    
    

    #region 메소드

    public override void DisplayInfo()
    {
        Console.Clear();
        Console.WriteLine($"==== {Name} 정보 ====");
        Console.WriteLine(($"Level: {Level}"));
        Console.WriteLine($"HP: {CurrentHp}/{MaxHp}");
        Console.WriteLine($"MP: {CurrentMp}/{MaxMp}");

        int attackBonus = EquipedWeapon != null ? EquipedWeapon.AttackBonus : 0;
        Console.WriteLine($"Attack: {AttackPower} (+{attackBonus})");
        int defenseBonus = EquipedArmor != null ? EquipedArmor.DefenseBonus : 0;
        Console.WriteLine($"Defense: {Defense}  (+{defenseBonus})");
        
        //장착 아이템 목록
        if (EquipedWeapon != null || EquipedArmor != null)
        {
            Console.WriteLine("\n[장착 중인 장비 목록]");
            if (EquipedWeapon != null)
            {
                Console.WriteLine($"무기: [{EquipedWeapon.Name}]");
            }

            if (EquipedArmor != null)
            {
                Console.WriteLine($"방어구:  [{EquipedArmor.Name}]");
            }
        }
        
    }
    
    //기본 공격 메소드 (override) Player -> Enemy
    
    public override int Attack(Character target)
    {
        //장착무기 또는 방어구에 따른 추가 데미지 계산
        int attackDamage = AttackPower;
        attackDamage += EquipedWeapon?.AttackBonus ?? 0;
        
        return target.TakeDamage(attackDamage);

    }
    
    //스킬 공격 (MP 소모) : Player 전용 메소드
    public int SkillAttack(Character target)
    {
        int mpCast = 15;
        
        // 스킬 공격 = 기본 공격 * 1.5배 데미지
        int skillDamage = (int)(AttackPower * 1.5);

        //장착무기 또는 방어구에 따른 추가 데미지 계산
        skillDamage += EquipedWeapon?.AttackBonus ?? 0;
        
        //MP 소모
        CurrentMp -= mpCast;
        
        //데미지 전달 및 리턴
        return target.TakeDamage(skillDamage);

    }
    
    //골드 획득 메서드
    public void GainGold(int amount)
    {
        Gold += amount;
        Console.WriteLine($"{amount}만큼의 골드 획득! 총 골드량 : {Gold}");
    }
    
    //장비 착용
    public void EquipItem(Equipment newEquipment)
    {
        Equipment? prevEquipment = null;
        switch (newEquipment.Slot)
        {
            case EquipmentSlot.Weapon:
                prevEquipment = EquipedWeapon;
                EquipedWeapon = newEquipment;
                break;
            case EquipmentSlot.Armor:
                prevEquipment = EquipedArmor;
                EquipedArmor = newEquipment;
                break;
            
        }
        //이전 장비 해제 메시지
        if (prevEquipment != null)
        {
            Console.WriteLine($"[{prevEquipment.Name}] 장착 해제");
        }
        
        Console.WriteLine($"{newEquipment.Name} 장착 완료!");
    }

    //장비 해제
    public Equipment UnEquipItem(EquipmentSlot slot)
    {
        Equipment? equipment = null;
        switch (slot)
        {
            case EquipmentSlot.Weapon:
                equipment = EquipedWeapon;
                EquipedWeapon = null;
                break;
            case EquipmentSlot.Armor:
                equipment = EquipedArmor;
                EquipedArmor = null;
                break;
        }

        if (equipment != null)
        {
            Console.WriteLine($"{equipment.Name} 장착 해제");
            return equipment;
        }

        return null;
    }

    public void SpendGold(int amount)
    {
        if (amount < Gold)
        {
            Gold -= amount;
        }
    }
    
    
    #endregion



}