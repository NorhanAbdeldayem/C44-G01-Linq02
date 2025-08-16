using static C44_G01_Linq02.ListGenerator;
namespace C44_G01_Linq02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Element Operators
            #region 1. Get first Product out of Stock 
            //var product = ProductsList.FirstOrDefault(p => p.UnitsInStock==0);
            //Console.WriteLine(product?.ProductName??"Not Found");
            #endregion
            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var product = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(product?.ProductName??"not found");

            #endregion
            #region 3. Retrieve the second number greater than 5 

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var number = Arr.Where(p => p > 5 ).ElementAt(1);
            //Console.WriteLine(number);

            #endregion

            #endregion

            #region Aggregate Operators
            #region 1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var odd = Arr.Count(p => p % 2 != 0);
            //Console.WriteLine(odd);
            #endregion

            #region 2. Return a list of customers and how many orders each has.
            //var lt = CustomersList.Select(p =>new { p.CustomerName , OrdersCount = p.Orders.Count() /* create varible to save count for each order*/});
            //foreach (var item in lt)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 3. Return a list of categories and how many products each has********************
            //var listCategories = ProductsList.Select(p => p.Category).Distinct().Select(c => new { category = c, productCount = ProductsList.Count( p => p.Category == c) });
            //foreach (var category in listCategories) 
            //{ 
            //    Console.WriteLine(category);
            //}



            #endregion

            #region 4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //Console.WriteLine(Arr.Count());
            #endregion

            // string[] words = File.ReadAllLines("dictionary_english.txt");//this line for 5,6,7,8

            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First


            //var numbersOfWords = words.Sum(w => w.Length);
            //Console.WriteLine($"Number Of Words : {numbersOfWords}");

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First)
            //var shortestWord = words.Min(w => w.Length);
            //Console.WriteLine(shortestWord);
            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var longestWord = words.Max(w => w.Length);
            //Console.WriteLine(longestWord);
            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var averagelength = words.Average(w => w.Length);
            //Console.WriteLine(averagelength);
            #endregion
            #endregion


            #region  Ordering Operators
            #region 1. Sort a list of products by name
            //var SortByName = ProductsList.OrderBy(p => p.ProductName);
            //foreach (var s in SortByName) 
            //{
            //    Console.WriteLine(s.ProductName);
            //}

            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types). *****************
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var sequence = words.Select
            //    (u => new
            //    {
            //        uppercase = u.ToUpper(),
            //        lowercase = u.ToLower()
            //    }
            //    );
            //foreach (var word in sequence) 
            //{
            //    Console.WriteLine(word);
            //}

            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type. 
            //var SequenceProperties = ProductsList.Select
            //(p => new
            //{
            //    p.ProductID,
            //    p.ProductName,
            //    Price = p.UnitPrice

            //});
            //foreach(var Product in SequenceProperties)
            //{
            //    Console.WriteLine(Product);
            //}
            #endregion

            #region 4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //    for ( int i =0; i<Arr.Length; i++)
            //{
            //    if (Arr[i] == i) Console.WriteLine($"{Arr[i]} : True");

            //    else Console.WriteLine($"{Arr[i]} : False");


            //}
            ////==================================LINQ=====================================
            //var result = Arr.Select((value, index) => new
            //{
            //    Value = value,
            //    IsEqual = (value == index)
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Value} : {item.IsEqual}");
            //}


            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.**************
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //for (int i = 0; i < numbersA.Length; i++)
            //{
            //    for (int j = 0; j < numbersB.Length; j++)


            //    {
            //        if (numbersA[i]== numbersB[j])
            //            Console.WriteLine($"{numbersA[i] }  =  { numbersB[j]}");
            //        else if (numbersA[i] < numbersB[j]) Console.WriteLine($"{numbersA[i]}  <  {numbersB[j]}");

            //        else  Console.WriteLine($"{numbersA[i]}  >  {numbersB[j]}");

            //    }
            ////============================LINQ ==================================
            //var result =
            //from a in numbersA
            //from b in numbersB
            //select new
            //{
            //    A = a,
            //    B = b,
            //    Relation = a == b ? "=" : (a < b ? "<" : ">")
            //};

            //    foreach (var item in result)
            //    {
            //        Console.WriteLine($"{item.A} {item.Relation} {item.B}");
            //    }
            #endregion

            #region 6. Select all orders where the order total is less than 500.00.*********************
            //var LessThan500 = CustomersList.SelectMany(p => where( p.Orders<500));
            // var Result = CustomersList.SelectMany(C => C.Orders);
            //var Result = from c in CustomersList
            //             from o in c.Orders
            //             where o.Total < 500.00M
            //             select o;
            //===============================Fluent=================================
            //var Result = CustomersList.SelectMany(c => c.Orders).Where(o => o.Total < 500.00M);


            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Order ID = {item.OrderID}  ,  the order total is less than 500.00 = {item.Total}");
            //}
            #endregion


            #region 7. Select all orders where the order was made in 1998 or later.
            var made1998 = CustomersList.SelectMany(o => o.Orders).Where(o => o.OrderDate.Year == 1998);
            foreach (var o in made1998)
            {
                Console.WriteLine(o);
            }
            #endregion
            #endregion
        }
    }
}
