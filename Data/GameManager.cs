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
        ConsoleUI.PressAnyKey();
        
        //TODO : 캐릭터 생성
        CreateCharacter();
        
        IsRunning = true;
        while (IsRunning)
        {
            ShowMainMenu();
        }
        
        //TODO : 인벤토리 초기화
        //TODO : 초기 아이템 지급
    }
    
    #endregion

    #region 프로퍼티

    public Player? Player { get; private set; }
    public bool IsRunning { get; private set; } = true;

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

        
    }

    #endregion

    #region 메인 메뉴

    public void ShowMainMenu()
    {
        Console.Clear();
        Console.WriteLine("\n╔══════════════════════════════════════════╗");
        Console.WriteLine("║                                          ║");
        Console.WriteLine("║                Main Menu                 ║");
        Console.WriteLine("║                                          ║");
        Console.WriteLine("╚══════════════════════════════════════════╝\n");
        
        Console.WriteLine("1. 상태 보기");
        Console.WriteLine("2. 인벤토리");
        Console.WriteLine("3. 상점");
        Console.WriteLine("4. 던전 입장(전투)");
        Console.WriteLine("5. 휴식(Hp/Mp 회복");
        Console.WriteLine("6. 게임 저장\n");
        
        Console.WriteLine("0. 게임 종료");
        
        Console.WriteLine("================================");
        Console.Write("0~6 사이의 값을 입력하세요: ");
        
        String? menuKey = Console.ReadLine();
        switch (menuKey)
        {
            case "1":
                Player.DisplayInfo();
                ConsoleUI.PressAnyKey();
                break;
            case "2":
                //TODO: 인벤토리 메뉴 
            case "3":
                //TODO: 상점 기능
            case "4":
                //TODO: 던전입장 전투 기능 넣기
            case "5":
                //TODO: 휴식기능 (HP/MP회복 기능) 추가
            case "6":
                //TODO: 게임 저장 기능
            case "0":
                IsRunning = false;
                ConsoleUI.PressAnyKey();
                break;
            default:
                Console.WriteLine("잘못된 값을 입력하였습니다!");
                ConsoleUI.PressAnyKey();
                break;
        }
        

    }
    }

    #endregion


        