# ShoppingCart

An ASP.NET Core MVC learning project for browsing products by category. Razor views display product images and prices. Entity Framework Core maps each category to its products in SQL Server.

## Run on Windows

Install the .NET 10 SDK and SQL Server Express LocalDB. From the repository root in PowerShell, run the following commands.

```powershell
cd ShoppingCart
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef database update
dotnet run --launch-profile http
```

Skip the tool installation if EF Core CLI 10 is already installed. The migration creates empty tables in the ShoppingCartDemo database. For another SQL Server instance, set the SHOPPINGCART_CONNECTION environment variable in the same terminal before running migrations and starting the app. Keep private connection strings out of Git.

## Try the catalog

Connect to `(localdb)\MSSQLLocalDB` with SQL Server Management Studio and run this optional example in a fresh demo database. The price is sample data.

```sql
USE ShoppingCartDemo;
INSERT INTO Category (CategoryName, CategoryImagePath)
VALUES ('Electronics', '~/images/Electronics.png');
DECLARE @category int = SCOPE_IDENTITY();
INSERT INTO Product (ProductName, Cost, ProductImage, ProductCategoryCategoryId)
VALUES ('Bluetooth speaker', 1499, '~/images/BlueToothSpeaker.png', @category);
```

Open [the category page](http://localhost:5262/) and select Electronics to see the speaker. [All products](http://localhost:5262/Product/Show) lists the full catalog.

## Work in progress

- The Add to Cart button needs a ProductController.AddToCart action and cart storage.
- Admin/Index passes a product list to a form that expects a single product. Separate the list and edit views and implement Admin/Save.
- Add access controls for administration before deploying.
