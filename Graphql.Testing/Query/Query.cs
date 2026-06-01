using ContentInGridGraph.Types;
using Graphql.Testing.Types;

namespace Graphql.Testing.Query
{
    public class Query
    {
        public Book GetBook() =>
            new Book
            {
                Title = "C# in depth.",
                Author = new Author
                {
                    Name = "Jon Skeet"
                }
            };

        public My GetMy(string myKey) =>
            MyHelper.GetMy(myKey);
    }
}
