using Demo.Data;
using System.Collections;
using System.Text.RegularExpressions;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Casting Operators

            // Immediate Execution

            #region Get Product Out of Stock

            // ToList()
            //List<Product> Result = ListGenerator.ProductList.Where(P => P.UnitsInStock == 0).ToList();

            // ToArray()
            //Product[] Result = ListGenerator.ProductList.Where(P => P.UnitsInStock == 0).ToArray();

            // ToDictionary()
            //Dictionary<long, Product> Result = ListGenerator.ProductList
            //    .Where(P => P.UnitsInStock == 0)
            //    .ToDictionary(P => P.ProductID);

            //Dictionary<long, string> Result = ListGenerator.ProductList
            //    .Where(P => P.UnitsInStock == 0)
            //    .ToDictionary(P => P.ProductID, P => P.ProductName);

            // ToHashSet()
            //HashSet<Product> Result = ListGenerator.ProductList
            //    .Where(P => P.UnitsInStock == 0)
            //    .ToHashSet();

            // OfType()
            //ArrayList Obj = new ArrayList()
            //{
            //    "Ahmed",
            //    "Omar",
            //    "Mai",
            //    1,
            //    2,
            //    3
            //};

            //var Result = Obj.OfType<double>();

            //foreach (var item in Result)
            //{
            //    //Console.WriteLine($"Key : {item.Key} | Data : {item.Value}");
            //    Console.WriteLine(item);
            //}

            #endregion

            #endregion
               
            #region Generation Operators

            // Deferred Execution

            // Valid Only With Fluent Syntax
            // Call Generation Operators From Class Enumerable ONLY (Static Methods)

            //var Result = Enumerable.Range(0, 100); // 0 : 99

            //Result = Enumerable.Repeat(3, 100);

            //var List = Enumerable.Empty<Product>();
            ////                  ==
            //List<Product> list = new List<Product>();

            //var list01 = Enumerable.Empty<int>();
            ////                  ==
            //List<int> list02 = new List<int>();

            //foreach (var item in Result)
            //{
            //    Console.Write($"{item} ");
            //}

            #endregion

            #region Set Operators [Union Family]

            //var Seq01 = Enumerable.Range(0, 100); // 0 : 99
            //var Seq02 = Enumerable.Range(50, 100); // 50 : 149

            // Union() => Remove Duplication
            //var Result = Seq01.Union(Seq02);

            // Concat() => Return Result with Duplication
            //var Result = Seq01.Concat(Seq02);

            // Intersect() => Common Values Between Them
            //var Result = Seq01.Intersect(Seq02);

            // Except() => Return Elements Existed in 1st Seq but not Existed in 2nd Seq
            //var Result = Seq01.Except(Seq02);

            // Distinct() => Remove Duplicate [Work With Concat] [Distinct + Concat] == Union
            //var Result = Seq01.Concat(Seq02);
            //Result = Result.Distinct();

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Quantifiers Operators [Return Bool]

            //var Result = ListGenerator.ProductList.Any();
            //var Result = ListGenerator.ProductList.Any(P => P.UnitsInStock > 1000);
            //var Result = ListGenerator.ProductList.All(P => P.UnitsInStock == 0);

            //var Seq01 = Enumerable.Range(0, 100); // 0 : 99
            //var Seq02 = Enumerable.Range(0, 100); // 0 : 99

            //var Result = Seq01.SequenceEqual(Seq02);

            //Console.WriteLine(Result);

            #endregion

            #region Zipping Operators

            //string[] Names = { "Omar", "Aya", "Hossam", "Ahmed", "Mai" };
            //int[] Numbers = Enumerable.Range(1, 10).ToArray();
            //char[] Chars = { 'A', 'B', 'C', 'D', 'E' };

            //var Result = Names.Zip(Chars);
            /*
             * (Omar , A)
             * (Aya , B)
             * (Hossam , C)
             * (Ahmed , D)
             */

            //var Result = Names.Zip(Numbers, Chars);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Grouping Operators

            // GroupBy

            #region Get Products Grouped By Category

            // Fluent Syntax
            //var Result = ListGenerator.ProductList.GroupBy(P => P.Category);

            // Query Syntax [Must End with Select or Group By]
            //var Result = from P in ListGenerator.ProductList
            //             group P by P.Category;

            #endregion

            #region Get Products out of Stock Grouped By Category

            //var Result = ListGenerator.ProductList.Where(P => P.UnitsInStock == 0).GroupBy(P => P.Category);

            //var Result = from P in ListGenerator.ProductList
            //             where P.UnitsInStock == 0
            //             group P by P.Category;

            #endregion

            #region Get Products in Stock Grouped By Category that contain more than 10 Products

            //var Result = ListGenerator.ProductList.Where(P => P.UnitsInStock > 0)
            //                                      .GroupBy(P => P.Category)
            //                                      .Where(P => P.Count() > 10);

            //var Result = from P in ListGenerator.ProductList
            //             where P.UnitsInStock > 0
            //             group P by P.Category
            //             into category
            //             where category.Count() > 10
            //             select category;

            #endregion

            #region Get Category Name of Products in Stock that contain more than 10 Products and Number of Products in each Category

            //var Result = ListGenerator.ProductList.Where(P => P.UnitsInStock > 0)
            //                                      .GroupBy(P => P.Category)
            //                                      .Where(C => C.Count() > 10)
            //                                      .Select(X => new
            //                                      {
            //                                          CategoryName = X.Key,
            //                                          CountOfProducts = X.Count()
            //                                      });

            //var Result = from P in ListGenerator.ProductList
            //             where P.UnitsInStock > 0
            //             group P by P.Category
            //             into category
            //             where category.Count() > 10
            //             select new
            //             {
            //                 CategoryName = category.Key,
            //                 CountOfProducts = category.Count()
            //             };

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            //foreach (var category in Result)
            //{
            //    Console.WriteLine(category.Key);
            //    foreach (var item in category)
            //    {
            //        Console.WriteLine($"\t{item.ProductName}");
            //    }
            //}

            #endregion

            #region Partitioning Operators

            // Take()
            //var Result = ListGenerator.ProductList.Take(10);
            //var Result = ListGenerator.ProductList.Where(P=>P.UnitsInStock==0).Take(1);
            // Return First 10 Products

            //==================================================
            //==================================================

            // Skip()

            //var Result = ListGenerator.ProductList.Skip(10);
            // Return will Skip First 10 Products and Get the Next

            //==================================================
            //==================================================

            // TakeLast()

            //var Result = ListGenerator.ProductList.TakeLast(10);

            //==================================================
            //==================================================

            // SkipLast()

            //var Result = ListGenerator.ProductList.SkipLast(10);

            //==================================================
            //==================================================

            //var Page01 = ListGenerator.ProductList.Take(10);
            //var Page02 = ListGenerator.ProductList.Skip(10).Take(10);
            //var Page03 = ListGenerator.ProductList.Skip(10).Skip(10).Take(10);

            //Console.WriteLine("===================Page 01===================");
            //foreach (var item in Page01)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("===================Page 02===================");
            //foreach (var item in Page02)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("===================Page 03===================");
            //foreach (var item in Page03)
            //{
            //    Console.WriteLine(item);
            //}

            //==================================================
            //==================================================

            // TakeWhile()

            //                0  1  2  3  4  5  6  7
            //int[] Numbers = { 5, 6, 7, 3, 1, 2, 4, 8 };

            ////var Result = Numbers.TakeWhile((N, I) => N > I); // 5 6 7

            //var Result = Numbers.SkipWhile(N => N % 3 != 0); // 2.6 = 2

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Let & INTO

            // Valid With Query Syntax

            //List<string> Names = new List<string>() { "Omar", "Mohamed", "Hossam", "Aya", "Mai" };
            // Remove Vowel Chars [A O U I E]

            //var Result = from N in Names
            //             select Regex.Replace(N,"[AOUIEaouie]",string.Empty)
            //             into NoVowelNames
            //             where NoVowelNames.Length > 3
            //             select NoVowelNames;

            //var Result = from N in Names
            //             let NoVowelNames = Regex.Replace(N,"[AOUIEaouie]",string.Empty)
            //             where NoVowelNames.Length > 3
            //             select NoVowelNames;

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
        }
    }
}
