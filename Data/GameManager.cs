using TextRPG.Utils;
using TextRPG.Models;

namespace TextRPG.Data;

public class GameManager
{
    // 싱글톤 패턴 (Singleton Pattern) 구현

    #region 싱글톤 패턴
    
    //내부 싱글톤
    private static GameManager instance;
    
    //외부 싱글톤
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameManager();
            }

            return instance;
        }
    }

    public GameManager()
    {
        
    }

    #endregion

    #region 게임 시작/종료

    public void StartGame()
    {
        ConsoleUI.ShowTitle();
        Console.WriteLine("빡센 게임에 오신것을 환영합니다!");
        
        //TODO : 캐릭터 생성
        CreateCharacter();
        //TODO : 인벤토리 초기화
        //TODO : 초기 아이템 지급
    }
    
    #endregion

    #region 프로퍼티

    private Player Player { get; set; }

    #endregion
    
    #region 캐릭터 생성

    private void CreateCharacter()
    {
        Console.Write("캐릭터 이름을 입력하세요 : ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            name = "무명용사";
        }
        
        Console.WriteLine($"{name}님이 게임에 접속하셨습니다.");
        
        Console.Write("직업을 선택하세요. \n 1. 전사 \n 2. 궁수 \n 3. 마법사 ");
        JobTypes job = JobTypes.None; //default Type
        
        string? input =  Console.ReadLine();
        while (true)
        {
            switch (input)
            {
                case "1":
                    job = JobTypes.Warrior;
                    break;
                case "2":
                    job = JobTypes.Archer;
                    break;
                case "3":  
                    job = JobTypes.Wizard;
                    break;
                default:
                    Console.WriteLine("잘못된 값을 입력하였습니다. 1, 2, 3 번 중 하나를 입력하세요.");
                    continue;
            }

            break;
        }

        Player = new Player(name, job);
        Console.WriteLine($"{name}님의 직업은 {job}입니다.");
        
        // Console.WriteLine($"{name}님의 HP => {Player.MaxHp}");
        // Console.WriteLine($"{name}님의 Mp => {Player.MaxMp}");
        // Console.WriteLine($"{name}님의 Attack => {Player.AttackPower}");
        // Console.WriteLine($"{name}님의 Defense => {Player.Defense}");
        
        Player.DisplayInfo();
    }

    #endregion
}