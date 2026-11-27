namespace TaskSeession05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            #region Q1
            //Console.WriteLine(book.password);
            // Compile-Time Error ==> Main cannot access the password field because it is private.
            // The private access modifier allows access only within the same class. 
            #endregion
            #region Q2
            //Console.WriteLine(book.copiesInStock); //outPut = 5;
            // The internal access modifier allows access within the same assembly.
            #endregion
            #region Q3
            //book.title = ".NET";
            //Console.WriteLine(book.title);// outPut = .NET;
            // The public access modifier allows access from anywhere.
            #endregion
            #region Q4
            //book.bookGenre = Genre.Science;// Assign Genre.Science to the bookGenre property and print its value.
            //Console.WriteLine(book.bookGenre);//outPut == Science;
            #endregion
            #region Q5
            //Console.WriteLine((int)Genre.Fiction);//outPut = 1;
            //Console.WriteLine((int)Genre.NonFiction);//outPut = 2;
            //Console.WriteLine((int)Genre.Science);//outPut = 3;
            #endregion
            #region Q6
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);//outPut =Fiction
            #endregion
            #region Q7
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());
            // Convert the Genre value to a string using ToString().
            // Output ==> Fiction
            #endregion
            #region Q8
            //string genreText = "Science";
            //Genre genre = (Genre)Enum.Parse(typeof(Genre),  genreText);
            //Console.WriteLine(genre);//outPut= Science
            #endregion
            #region Q9
            //string genreText = "Mystery";
            //bool isParsed = Enum.TryParse(genreText, out Genre genre);
            //Console.WriteLine(isParsed?genre.ToString():"UnKnow genre");//outPut==> UnKnow genre

            #endregion
        }
    }
}
