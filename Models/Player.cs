namespace TextRPG.Models;

public class Player : Character
{
    #region 프로퍼티

    public JobTypes Job { get; private set; }
    public int Gold { get; private set; }
        
    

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
        base.DisplayInfo();
        Console.WriteLine($"Gold: {Gold}");
        Console.WriteLine(($"==============="));
    }
    
    //기본 공격 메소드 (override) Player -> Enemy
    
    public override int Attack(Character target)
    {
        //TODO: 장착무기 또는 방어구에 따른 추가 데미지 계산
        int attackDamage = AttackPower;
        return target.TakeDamage(attackDamage);

    }
    
    //스킬 공격 (MP 소모) : Player 전용 메소드
    public int SkillAttack(Character target)
    {
        int mpCast = 15;
        
        // 스킬 공격 = 기본 공격 * 1.5배 데미지
        int skillDamage = (int)(AttackPower * 1.5);

        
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
    
    #endregion



}