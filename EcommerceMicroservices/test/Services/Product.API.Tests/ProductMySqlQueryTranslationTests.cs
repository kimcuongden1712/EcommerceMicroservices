using System.Data;
using System.Data.Common;
using Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Product.API.Entities;
using Product.API.Persistence;
using Product.API.Repositories;
using Product.API.Contracts.V1;

namespace Product.API.Tests;

public sealed class ProductMySqlQueryTranslationTests
{
    [Theory]
    [InlineData(ProductSortOrder.Newest)]
    [InlineData(ProductSortOrder.PriceAscending)]
    [InlineData(ProductSortOrder.PriceDescending)]
    public async Task Public_listing_translates_with_mysql_provider(ProductSortOrder sort)
    {
        var commands = new CaptureListingSql();
        using var context = new ProductContext(new DbContextOptionsBuilder<ProductContext>()
            .UseMySQL("Server=localhost;Database=translation_only")
            .AddInterceptors(new SuppressConnection(), commands).Options);
        var unit = new UnitOfWork<ProductContext>(context);
        var categories = new CategoryRepository(context, unit);
        var uploads = new ProductImageUploadRepository(context, unit, new RepositoryBase<ProductImages, long, ProductContext>(context, unit));
        var images = new ProductImageRepository(context, unit, uploads, new RepositoryBase<Products, long, ProductContext>(context, unit), categories);
        var products = new ProductRepository(context, unit, new ProductVariantsRepository(context, unit), categories, images);
        await Assert.ThrowsAsync<TranslationCompletedException>(() => products.GetProductsAsync(
            new ProductListQuery("tee", null, "BLK", "XS", 100, 10000, sort, 2, 3), TestContext.Current.CancellationToken));
        Assert.Equal(2, commands.Commands.Count);
        Assert.Contains("COUNT", commands.Commands[0], StringComparison.OrdinalIgnoreCase);
        var listing = commands.Commands[1];
        Assert.Contains("ORDER BY", listing, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("LIMIT", listing, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("OFFSET", listing, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("MIN(", listing, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(sort == ProductSortOrder.Newest ? "PublishedAt" : "PriceMinor", listing);
        if (sort != ProductSortOrder.PriceAscending) Assert.Contains("DESC", listing);
    }
    private sealed class SuppressConnection : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result,
            CancellationToken cancellationToken = default) => ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class CaptureListingSql : DbCommandInterceptor
    {
        public List<string> Commands { get; } = [];
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            Commands.Add(command.CommandText);
            if (Commands.Count > 1) throw new TranslationCompletedException();
            // Let COUNT complete locally so the separately translated page query is reached.
            var table = new DataTable();
            table.Columns.Add("count", typeof(int));
            table.Rows.Add(30);
            return ValueTask.FromResult(InterceptionResult<DbDataReader>.SuppressWithResult(table.CreateDataReader()));
        }
    }

    private sealed class TranslationCompletedException : Exception { }
    private sealed class StopBeforeConnecting : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result,
            CancellationToken cancellationToken = default) => throw new TranslationCompletedException();
    }

    [Fact]
    public async Task Ready_primary_image_query_translates_with_mysql_provider_before_opening_connection()
    {
        // This checks SQL translation, not MySQL execution. The interceptor prevents any network access.
        using var context=new ProductContext(new DbContextOptionsBuilder<ProductContext>()
            .UseMySQL("Server=localhost;Database=translation_only").AddInterceptors(new StopBeforeConnecting()).Options);
        var unit=new UnitOfWork<ProductContext>(context);
        var uploads=new ProductImageUploadRepository(context,unit,new RepositoryBase<ProductImages,long,ProductContext>(context,unit));
        var images=new ProductImageRepository(context,unit,uploads,new RepositoryBase<Products,long,ProductContext>(context,unit),new CategoryRepository(context,unit));
        await Assert.ThrowsAsync<TranslationCompletedException>(()=>images.HasReadyPrimaryImageAsync(1,TestContext.Current.CancellationToken));
    }
}
