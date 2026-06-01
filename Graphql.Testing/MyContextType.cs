using HotChocolate.ApolloFederation.Types;
using HotChocolate.Resolvers;
using System.ComponentModel;

namespace ContentInGridGraph.Types;

public class My
{
    //[ID]
    //[Key]
    public string MyKey { get; set; } = default!;
    public string StoreKey { get; set; } = default!;
    public int Age { get; set; } = 26;
    public DateTime DateOfBirth { get; set; } = default!;
    public bool IsLoyaltyMember { get; set; } = true;

    public List<string> UserSegments { get; set; } = [];

    public CartFulfilment FulfilmentInfo { get; set; } = default!;

}

public class CartFulfilmentType : ObjectType<CartFulfilment> { }


public class MyContextType : ObjectType<My>
{
    protected override void Configure(IObjectTypeDescriptor<My> descriptor)
    {
        descriptor.Name("My");
        descriptor.Key("myKey").ResolveReferenceWith(_ => ResolveByMyKey(default!)); ;

        descriptor
           .Field(f => f.MyKey)
           .Type<NonNullType<IdType>>();

        //descriptor
        //    .Field(f => f.StoreKey)
        //    .Type<NonNullType<StringType>>()
        //    .Resolve(ctx =>
        //    {
        //        return "9057";  // test data
        //    });

        //descriptor
        //   .Field(f => f.FulfilmentInfo)
        //   .Type<NonNullType<CartFulfilmentType>>()
        //   .Resolve(ctx =>
        //   {
        //       return new CartFulfilment
        //       {
        //           Method = "Instore",
        //           StartTime = DateTimeOffset.UtcNow,
        //           EndTime = DateTimeOffset.UtcNow.AddHours(2)
        //       };
        //   });

    }

    private static My ResolveByMyKey(string myKey)
    {
        return MyHelper.GetMy(myKey);
    }
}

[GraphQLName("CartFulfilment")]
public class CartFulfilment
{
    public string? Method { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
}



public static class MyHelper
{
    public static My GetMy(string myKey)
    {
        // In a real application, you would retrieve the data from a database or another source.
        return new My
        {
            MyKey = myKey,
            StoreKey = "9057",
            Age = 28,
            IsLoyaltyMember = false,
            UserSegments = ["rewards-member"],
            FulfilmentInfo = new CartFulfilment
            {
                Method = "Instore",
                StartTime = DateTimeOffset.UtcNow.Date    ,
                EndTime = DateTimeOffset.UtcNow.AddHours(2).Date
            }
        };
    }
}

/*
//[Key("Type seachparmval")]
//public class ProductResult {

//    public ProductResult(string SearchInputs)
//    {

//    }


//    public string Type { get; set; }
//    public string seachparmval { get; set; }


//    public string SomeProductData { get; set; }
//}



//public class ContentInGridCarousel
//{
//    public string ProductContextKey { get; set; } = "product-context-key";
//    public string SomeContextData { get; set; } = "content team ralated data";


//    public ProductResult Products { get; set; } = new ProductResult();





//    public ByGroup ProductsByGroup { get; set; } = new ByGroup { groupKey = ??? };
//    public ByFav ProductsByFav { get; set; } = new ByFav { favKey = "1" };

//}


//public interface IResult
//{

//}


//public class ByGroup: IResult
//{
//    [Key]
//    public string? groupKey { get; set; }

//}

//public class ByFav: IResult
//{
//    public string? favKey { get; set; }
//}




//public class ContentPages
//{

//    public string? SomeContentValues { get; set; }

//    public List<ProductSummary> Top10Products { get; set; }

//}

//public class ContentPagesType : ObjectType<ContentPages>
//{
//    protected override void Configure(IObjectTypeDescriptor<ContentPages> descriptor)
//    {
//        descriptor.Name("ContentPages");
//        descriptor.Field("products")
//            .Argument("searchInput", a => a.Type<NonNullType<CompositeSearchInputType>>())
//            .ResolveWith<MySearchResolver>(r => r.ProductSearch(default!, default!, default!, default!, default!))
//            .Type<ProductPagedResponseV2Model>()
//            .Requires("storeKey age userSegments fulfilmentInfo{method startTime endTime}");
//    }
//}   



//[Key("id ")]
//[ExtendServiceType]
//public class ProductSummary
//{

//    [ID]
//    public string Id { get; set; }
//}

//public class CompositeSearchInput
//{
//    public ProductGroupSearch? ByProductGroupKey { get; set; }

//    public ISearchParameters ToSearchParameters()
//    {
//        var parameters = new ISearchParameters?[]
//        {
//            ByProductGroupKey
//        };

//        return parameters.FirstOrDefault(x => x != null)
//               ?? throw new InvalidOperationException(
//                   "No search parameters provided. Exactly one search type must be specified.");
//    }
//}


//public class ProductGroupSearch : ISearchParameters
//{
//    public ProductGroupType Value { get; set; }
//    public ProductGroupSortType SortBy { get; set; }
//    public int? PageIndex { get; set; } = 0;
//    public int? PageSize { get; set; } = 20;

//    Enum ISearchParameters.SortBy
//    {
//        get => SortBy;
//        set => SortBy = (ProductGroupSortType)value;
//    }

//    string? ISearchParameters.Value
//    {
//        get => Value.ToString();
//        set
//        {
//            if (value != null && Enum.TryParse(value, true, out ProductGroupType result))
//            {
//                Value = result;
//            }
//            else
//            {
//                throw new ArgumentException($"Invalid ProductGroupType value: {value}");
//            }
//        }
//    }
//}

//public enum ProductGroupType
//{
//    [Description("Product group by grocery")]
//    GROCERY,

//    [Description("Product group by monetary value")]
//    MONETARY,

//    [Description("Product group by regulated status")]
//    REGULATED
//}

//public enum ProductGroupSortType
//{
//    [Description("Sort by relevance")] RELEVANCE,
//    [Description("Sort by favourites")] FAVOURITES,

//    [Description("Sort by price (high to low)")]
//    PRICE_HIGH_LOW,

//    [Description("Sort by price (low to high)")]
//    PRICE_LOW_HIGH,

//    [Description("Sort by unit price (low to high)")]
//    CUP_PRICE_LOW_HIGH
//}

//public interface ISearchParameters
//{
//    string? Value { get; set; }
//    Enum SortBy { get; set; }
//    int? PageIndex { get; set; }
//    int? PageSize { get; set; }
//}
*/
