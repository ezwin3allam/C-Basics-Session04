using System.Drawing;

namespace C__Basics_Session04
{
    internal class Program
    {
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");

        }


        public static void PrintBookTitle(string title)
        {
            Console.WriteLine($"Book title: {title}");

        }




        public static void AddBonusPages(int pages)
        {
            pages += 50;

            

        }

        public static void ApplyDiscount(double[] prices2)
        {

            prices2[0] -= 5;

        }


        public static void AddBonusPagesByRef(ref int pages2)
        {

            pages2 += 50;

        }

        public static void ReplaceArray(ref double[] prices)
        {
              prices = new double[] { 10.0, 12.5, 15.0 };



        }


        public static bool TryGetPrice(string title, out double price)
        {

            if (title=="Clean Code")
            {
                price = 25.5;
                return true;
                
            }
            else {

                price = 0;
;                return false;
            }

        }

        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book title: {title} pages: {pages}");

        }



        public static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title); 
            }

        }








        static void Main(string[] args)
        {
            #region 1

            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);


            #endregion


            #region 2
            int[,] shelfCopies = { { 3, 5 },
                                   { 1, 4 }  };


            Console.WriteLine(shelfCopies[1, 0]);


            #endregion

            #region 3

            PrintWelcomeMessage();



            #endregion



            #region 4

            PrintBookTitle("Clean Code");





            #endregion


            #region 5

            int pages = 400;
            AddBonusPages(pages);

            Console.WriteLine(pages);

            // the output should be 400 because c# only sends a copy  of the value to the method because int is value type, pages outside the method remains 400




            #endregion


            #region 6

            double[] prices2 = {25.5, 40.0 };
            ApplyDiscount(prices2);
            Console.WriteLine(prices2[0]);


            /* i expect the value to change because we passed prices to the method and prices array is reference type,
             * so prices here and inside the method look at the same reference in memory. */


            #endregion


            #region 7

            int pages2 = 400;

            AddBonusPagesByRef(ref pages2);
            Console.WriteLine(pages2);

            /* the value will change and become 450 because pages is now passed by reference instead of by value using (ref),
             * any changes made isnide the method affects the original variable */



            #endregion

            #region 8

            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);

            #endregion



            #region 9

            if (TryGetPrice("Clean Code", out double Price))
            {
                Console.WriteLine(Price);
            }




            #endregion



            #region 10


            PrintBookInfo("The alchemist");
            PrintBookInfo("the alchemist", 500);




            #endregion

            #region 11

            PrintBookInfo(pages: 250, title: "game of thrones");





            #endregion



            #region 12

            PrintAllTitles("now you see me", "The alchemist", "game of Thrones");




            #endregion
















        }
    }
}
