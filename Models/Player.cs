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
        maxHp: 100,
        maxMp: 50,
        attackPower: 20,
        defense: 10,
        level: 1
    )
    {
        Job = job;
        Gold = 1000; //초기 골드 설정
        Console.WriteLine("캐릭터 생성 완료됨!!!!!!!!!");
    }

    #endregion
    
    
}