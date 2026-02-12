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
        level: 10
    )
    {
        Job = job;
        Gold = 1000; //초기 골드 설정
        Console.WriteLine("캐릭터 생성 완료됨!!!!!!!!!");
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

    #endregion



}