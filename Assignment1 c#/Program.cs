namespace Assignment1_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //All questions use the same theme: a Book with a Title and Pages. Try each one yourself before
            //checking the answer.

            #region question1 
            //Q01. Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a
            //variable of type object.Print it.
            object book = new Book();
            Console.WriteLine(book);


            #endregion
            #region question2 
            //Q02. Using the Book class above, print the result of calling ToString(), Equals() (compare book with
            //itself), GetHashCode(), and GetType() on book.
            Console.WriteLine(book.ToString());
            bool res = Equals(book, book);
            Console.WriteLine(res);
            Console.WriteLine(book.GetHashCode());
            Console.WriteLine(book.GetType());
            #endregion
            #region question3
            //Q03. Look at the line below. Is it a compile-time error, a runtime error, or a logical error? Fix it.
            //int pages = "464";
            //it is a compile time error ,because it appears in the compile time while i'm writing the code.
            //int pages=464;

            #endregion
            #region question4\
            //Q04. Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot divide by
            //zero", and then prints "Done" in a finally block
            int x = 10;
            int y = 0;
            int result;
            try
            {
                result = x / y;

            }
            catch (Exception ex)
            {
                Console.WriteLine("cannot divide by zero");

            }
            finally
            {
                Console.WriteLine("Done");
            }
            #endregion
            #region question5 
            //Q05. Declare an int pages = 300; then store it in a double variable without using a cast
            int pages = 300;
            double Pages = pages;
            #endregion
            #region question6 
            //Q06. Declare a double price = 49.99; then convert it into an int using a cast
            double price = 49.99;
            int Price = (int)price;
            #endregion
            #region question7 
            //Q07. Given string pagesText = "464";, convert it into an int using the Convert class.
            string pagesText = "464";
            int page = Convert.ToInt32(pagesText);
            Console.WriteLine(page);
            #endregion
            #region question8
            //Q08.Given string yearText = "2023";, convert it using int.Parse().Then given string badText = "abc";,
            //use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.
            string yearText = "2023";
            int year = int.Parse(yearText);
            string badText = "ABC";
            bool bad;
            do
            {
                bad = int.TryParse(badText, out int badTxt);

            } while (bad == true);

            if (bad == false)
            {
                Console.WriteLine("invalid number");
            }
            #endregion
            #region question9
            //Q09. Given int pages = 464;, convert it into a string using ToString() and print its type using GetType()
            //to prove it's now a string
            int Page = 464;
            string Pages1 = Page.ToString();
            Console.WriteLine(Pages1.GetType());
            #endregion
            #region question10   
            //Q10. Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int
            // variable, and print both.
            int copies = 100;
            object obj = copies;
            int copy = (int)obj;
            Console.WriteLine($"obj: {obj}, copy :{copy}");
            #endregion
        }
    }
}
