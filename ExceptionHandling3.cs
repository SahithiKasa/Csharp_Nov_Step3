using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandling3
{
    class FoodService
    {
        public string GetFoodItem { get; set; }
        public string GetFoodCategory { get; set; }
    }

    class Program
    {
        static void RestaurantOrder(FoodService foodService)
        {
            string getFoodItem = foodService.GetFoodItem;
            String getFoodCategory = foodService.GetFoodCategory;


            if(getFoodItem=="Pasta"  && getFoodCategory=="Italian")
            {
                Console.WriteLine("You have ordered Italian Pasta.");
            }

            else
            {
                try
                {
                    getFoodItem = getFoodItem.Replace(getFoodItem, "Maggie");
                    getFoodCategory = getFoodCategory.Replace(getFoodCategory, "Chinese");
                    Console.WriteLine($"Restaurant has the {getFoodItem} ,and its category is {getFoodCategory}");


                }

                catch (Exception ex)
                {
                    Console.WriteLine("Particular food item is not present in restaurant...");
                }
                finally
                {
                    Console.WriteLine("Exception handles the errors..");
                }

                Console.WriteLine("Hello world ... what are you doing .....Code has executed");
            }

        }

        static void Main()
        {
            string FoodItem = null;
            string FoodCategory = "Italian";


            FoodService foodService = new FoodService
            {
                GetFoodItem = FoodItem,
                GetFoodCategory=FoodCategory
            };
            RestaurantOrder(foodService);
            
        }
    }
    }


        