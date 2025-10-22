namespace Upcasting_Params_Enum_Struct_Nullable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Enum

            int input = Convert.ToInt32(Console.ReadLine());

            switch (input)
            {
                case (int)WeekDays.Sunday:
                    Console.WriteLine("Bazar");
                    break;
                case (int)WeekDays.Saturday:
                    Console.WriteLine("Senbe");
                    break;
                case (int)WeekDays.Friday:
                    Console.WriteLine("Cume");
                    break;
                case (int)WeekDays.Thursday:
                    Console.WriteLine("Cume axsami");
                    break;
                case (int)WeekDays.Wednesday:
                    Console.WriteLine("Cersenbe");
                    break;
                case (int)WeekDays.Tuesday:
                    Console.WriteLine("Cersenbe axsami");
                    break;
                case (int)WeekDays.Monday:
                    Console.WriteLine("Bazar ertesi");
                    break;
                default:
                    Console.WriteLine("Heftenin gunleri 1-7 arasinda olmalidir");
                    break ;
            }


            int AuthorID = Convert.ToInt32(Console.ReadLine());
            switch (AuthorID)
            {
                case (int)Authors.HarukiMurakami:
                    Console.WriteLine("Haruki Murakami");
                    break;
                case (int)Authors.DrSeuss:
                    Console.WriteLine("Dr.Seuss");
                    break;
                case (int)Authors.ErnestHemingway:
                    Console.WriteLine("Ernest Hamingway");
                    break;
                case (int)Authors.EdqarAllanPo:
                    Console.WriteLine("Edgar Allan Po");
                    break;
                default: Console.WriteLine("Duzgun ID daxil edilmeyib");
                    break;

                    #endregion
                    #region Params
                    String[] names = { "Mecidov Nail", "Mansurov Mail", "Eliyev Hikmet", "Ehmedli Huseyin?"};

                    GetNames(names);
                    #endregion
                    #region Null
                    Practice practice = new();
                    Console.WriteLine(practice);
                    #endregion

                    #region Struct
                    TestInfo testInfo = new();
                    Console.WriteLine(testInfo.ToString());

                    #endregion

                    //int a = 555;
                    //byte b = a;

                    #region Upcasting
                    BabyGiraffe babyGiraffe = new BabyGiraffe();
            Animal babyZebra = babyGiraffe;

            babyZebra.Eat();

            BabyDragon babyDragon = new BabyDragon();
            Dragon dragon = babyDragon;

            dragon.Eat();

            Leaf leaf = new Leaf();
            Log log = leaf;
            log.Growth();

            #endregion

        }}

        #region Enum
        enum WeekDays
        {
            Monday = 1,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
            
        }

        enum Authors
        {

            HarukiMurakami = 77,
            ErnestHemingway = 98,
            DrSeuss = 21,
            EdqarAllanPo = 3
        }

        #endregion

        #region Params
        static void GetNames(params string[] SStrings)
        {
            foreach (var item in SStrings)
            {
                Console.WriteLine(item);
            }
        }
        #endregion
    }

    #region Null
    public class Practice()
    {
        public int? Age { get; set; }
    }
    #endregion

    #region Struct
    struct TestInfo
    {
        public string Name { get; set; }
        public int Id { get; set; }
    }
    #endregion
}
