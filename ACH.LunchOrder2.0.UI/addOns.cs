namespace ACH.LunchOrder2._0.UI
{
    using System.Collections.Generic;

    namespace ACH.LunchOrder2.BL
    {
        public class MenuRepository
        {
            public List<MenuItem> MainCourses { get; private set; }
            public List<MenuItem> AddOns { get; private set; }

            public MenuRepository()
            {
                MainCourses = new List<MenuItem>();
                AddOns = new List<MenuItem>();
                PopulateMainCourses();
            }

            private void PopulateMainCourses()
            {
                MainCourses.Add(new MenuItem("Hamburger", 5.99));
                 MainCourses.Add(new MenuItem("Pizza", 6.99));
                    MainCourses.Add(new MenuItem("Salad", 4.99));
            }

            public void LoadAddOns(string mainCourse)
            {
                AddOns.Clear();

                if (mainCourse == "Hamburger")
                {
                    AddOns.Add(new MenuItem("Lettuce, tomato, onions", 0.75));
                       AddOns.Add(new MenuItem("Mayonnaise and mustard", 0.75));
                    AddOns.Add(new MenuItem("French fries", 0.75));
                }
                else if (mainCourse == "Pizza")
                {
                    AddOns.Add(new MenuItem("Pepperoni", 0.50));
                    AddOns.Add(new MenuItem("Sausage", 0.50));
                    AddOns.Add(new MenuItem("Olives", 0.50));
                }
                else if (mainCourse == "Salad")
                {
                    AddOns.Add(new MenuItem("Croutons", 0.25));
                        AddOns.Add(new MenuItem("Bacon bits", 0.25));
                    AddOns.Add(new MenuItem("Bread sticks", 0.25));
                }
            }
        }
    }
}
