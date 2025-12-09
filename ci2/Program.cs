namespace ci2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // # 1


            //Console.WriteLine("=== Task 1: Anonymous Method (Rainbow RGB) ===");

            //Func<string, (int R, int G, int B)> getRGB = delegate (string color)
            //{
            //    switch (color.ToLower())
            //    {
            //        case "red": return (255, 0, 0);
            //        case "orange": return (255, 165, 0);
            //        case "yellow": return (255, 255, 0);
            //        case "green": return (0, 128, 0);
            //        case "blue": return (0, 0, 255);
            //        case "indigo": return (75, 0, 130);
            //        case "violet": return (238, 130, 238);
            //        default: throw new Exception("Unknown rainbow color");
            //    }
            //};

            //var rgb = getRGB("green");
            //Console.WriteLine($"Green RGB = {rgb.R}, {rgb.G}, {rgb.B}");


            // # 2


            //Console.WriteLine("\n=== Task 2: Backpack Events ===");

            //Backpack bp = new Backpack()
            //{
            //    Color = "Black",
            //    Brand = "Nike",
            //    Material = "Nylon",
            //    Weight = 1.2,
            //    Capacity = 10
            //};

            //bp.OnAddItem += delegate (string item)
            //{
            //    Console.WriteLine($"Item added: {item}");
            //};

            //bp.OnRemoveItem += delegate (string item)
            //{
            //    Console.WriteLine($"Item removed: {item}");
            //};

            //bp.OnChangeItem += delegate (string item)
            //{
            //    Console.WriteLine($"Item changed to: {item}");
            //};

            //bp.AddItem("Bottle", 2);
            //bp.AddItem("Laptop", 5);
            //bp.RemoveItem("Bottle", 2);
            //bp.ChangeItem("Laptop", "Tablet", 3);

            // # 3

            Console.WriteLine("\n=== Task 3: Lambda Divisible Counter ===");

            int[] arr = { 7, 14, 20, 21, 28, 35, 49, 50, 70 };

            Func<int[], int, int> countDivisible =
                (numbers, divisor) => {
                    int count = 0;
                    foreach (var n in numbers)
                        if (n % divisor == 0)
                            count++;
                    return count;
                };

            Console.WriteLine("Divisible by 7: " + countDivisible(arr, 7));
            Console.WriteLine("Divisible by 5: " + countDivisible(arr, 5));
            Console.WriteLine("Divisible by 10: " + countDivisible(arr, 10));


        }
    }
}
