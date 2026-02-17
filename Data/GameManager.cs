using TextRPG.Utils;
using TextRPG.Models;
using TextRPG.Systems;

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

    private GameManager()
    {
        //시스템 초기화
        BattleSystem = new BattleSystem();
        
        Shop = new ShopSystem();
    }


    #endregion

    #region 게임 시작/종료

    public void StartGame(bool loadedGame = false)
    {
        ConsoleUI.ShowTitle();
        Console.WriteLine("빡센 게임에 오신것을 환영합니다!");
        ConsoleUI.PressAnyKey();

        if (!loadedGame)
        {
            //캐릭터 생성
            CreateCharacter();
            ConsoleUI.PressAnyKey();
        
            //인벤토리 초기화
            Inventory = new InventorySystem();
        
            //초기 아이템 지급
            SetupInitItems();
            ConsoleUI.PressAnyKey();
        }
        
        IsRunning = true;
        while (IsRunning)
        {
            ShowMainMenu();
        }

    }

    #endregion

    #region 프로퍼티

    // 플레이어 캐릭터
    public Player? Player { get; private set; }
    
    //전투 시스템 초기화
    public BattleSystem BattleSystem { get; private set; }
    
    //인벤토리 시스템 초기화
    public InventorySystem Inventory { get; private set; }
    
    //상점 시스템 초기화
    public ShopSystem Shop { get; private set; }
    
    // 게임 종료 여부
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
        JobTypes job; //default Type

        
        while (true)
        {
            string? input = Console.ReadLine();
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
        //입력한 이름, 직업으로 플레이어 생성
        Player = new Player(name, job);
        Console.WriteLine($"[{name}]님의 직업은 {job}입니다.");
        
        

    }
    //초기 아이템 지급
    private void SetupInitItems()
    {
        //기본장비
        //Inventory.AddItem(Equipment.CreateWeapon("목검"));
        //Inventory.AddItem(Equipment.CreateArmor("천갑옷"));
        //Console.WriteLine("\n초기 장비가 지급되었습니다!");
        var weapon = Equipment.CreateWeapon("목검");
        var armor = Equipment.CreateArmor("천갑옷");
        //var 문법 많이 쓰임. 익숙해져야 함
        Inventory.AddItem(weapon);
        Inventory.AddItem(armor);

        Player.EquipItem(weapon);
        Player.EquipItem(armor);
        
        //포션지급
        Inventory.AddItem(Consumable.CreatePotion("체력포션"));
        Inventory.AddItem(Consumable.CreatePotion("체력포션"));
        Inventory.AddItem(Consumable.CreatePotion("마나포션"));
        Console.WriteLine("\n초기 물약이 지급되었습니다!");
        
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
        Console.WriteLine("5. 휴식(Hp/Mp) 회복");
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
                //인벤토리 메뉴 
                Inventory.ShowInventoryMenu(Player);
                ConsoleUI.PressAnyKey();
                break;
            case "3":
                //상점 기능
                Shop.ShowShopMenu(Player, Inventory);
                ConsoleUI.PressAnyKey();
                break;
            case "4":
            // 던전입장 전투 기능 넣기
                EnterDungeon();
                break;
            case "5":
                //휴식기능 (HP/MP회복 기능) 추가
                Rest();
                ConsoleUI.PressAnyKey();
                break;
            case "6":
                //게임 저장 기능
                SaveGame();
                break;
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
    
    #endregion

    #region 메뉴 기능

    //던전 입장
    private void EnterDungeon()
    {
        Console.Clear();
        Console.WriteLine("\n던전에 입장합니다...");
        //적 캐릭터 생성
        Enemy enemy = Enemy.CreateEnemy(Player.Level);
        
        //전투 시작
        BattleSystem.StartBattle(Player, enemy);
        Console.WriteLine("\n던전 탐험을 마치고 마을로 돌아갑니다...");
        ConsoleUI.PressAnyKey();
        
    }
    
    //휴식 (Hp/Mp)회복
    private void Rest()
    {
        //상수(Constant)
        const int restCost = 50;
        Console.Clear();
        Console.WriteLine("\n여관에서 휴식을 취합니다...");
        Console.WriteLine($"\n[여관 비용: {restCost}골드]");

        if (Player.Gold < restCost)
        {
            Console.WriteLine("\n골드가 부족합니다.");
            ConsoleUI.PressAnyKey();
            return;
        }
        Console.Write("\n휴식을 취하겠습니까? (y/n): ");
        if (Console.ReadLine().ToLower() == "y")
        {
            Player.SpendGold(restCost);
            Player.HealHp(Player.MaxHp);
            Player.HealMp(Player.MaxMp);
            Console.WriteLine("\n휴식을 취했습니다. HP와 MP모두 회복되었습니다.");
            ConsoleUI.PressAnyKey();
        }
        
        
    }
    
    #endregion

    #region 저장/로드 기능

    //저장 기능
    private void SaveGame()
    {
        if (Player == null || Inventory == null)
        {
            Console.WriteLine("\n저장할 게임 데이터가 없습니다.");
            ConsoleUI.PressAnyKey();
            return;
        }

        if (SaveLoadSystem.SaveGame(Player, Inventory))
        {
            Console.WriteLine("\n정상적으로 게임이 저장되었습니다!");
            ConsoleUI.PressAnyKey();
        }
    }
    
    //로드 기능
    public bool LoadGame()
    {
        var saveData = SaveLoadSystem.LoadGame();
        if (saveData == null) return false;
        //1. Player 복원
        Player = SaveLoadSystem.LoadPlayer(saveData);
        //2. Inventory 복원
        Inventory = SaveLoadSystem.LoadInventory(saveData.itemData, Player);
        //3. 장착 아이템 복원
        SaveLoadSystem.LoadEquipedItems(Player,saveData.playerData, Inventory);
        
        Console.WriteLine("게임을 불러왔습니다");
        ConsoleUI.PressAnyKey();
        return true;
    }

    #endregion
}


        