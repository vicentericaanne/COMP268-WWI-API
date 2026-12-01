using DemoWebAPI.Data;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;
using DemoWebAPI.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args); // builds host

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

//registers AppDbContext using in memory database, which can be later swapped for SQL server.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("MyDb"));

//register WideWorldContext using SQL server
builder.Services.AddDbContext<WideWorldContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("WWIConString")));

//register the repository in the DI container
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrdersRepository, OrderRepository>();
builder.Services.AddScoped<IDeliveryTrackingService, DeliveryTrackingService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthorization();

//app.MapControllers();

////create a scope to access the EF Core services
//using (var scope = app.Services.CreateScope())
//{
//    //capture the EFCore DB Service, in this case it is an in-memory services
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    //if there are no customers in the database
    //if (!db.Customers.Any())
    //{
    //    //add customers!
    //    db.Customers.AddRange(
    //        new Customer { Id = 1, Name = "Bedecs Anna", City = "Seattle", PhoneNumber = "206-555-0101" },
    //        new Customer { Id = 2, Name = "Gratacos Solsona Antonio", City = "Boston", PhoneNumber = "617-555-0202" },
    //        new Customer { Id = 3, Name = "Axen Thomas", City = "Los Angeles", PhoneNumber = "310-555-0303" },
    //        new Customer { Id = 4, Name = "Lee Christina", City = "New York", PhoneNumber = "212-555-0404" },
    //        new Customer { Id = 5, Name = "O’Donnell Martin", City = "Minneapolis", PhoneNumber = "612-555-0505" },
    //        new Customer { Id = 6, Name = "Pérez-Olaeta Francisco", City = "Milwaukee", PhoneNumber = "414-555-0606" },
    //        new Customer { Id = 7, Name = "Xie Ming-Yang", City = "Boise", PhoneNumber = "208-555-0707" },
    //        new Customer { Id = 8, Name = "Andersen Elizabeth", City = "Portland", PhoneNumber = "503-555-0808" },
    //        new Customer { Id = 9, Name = "Mortensen Sven", City = "Salt Lake City", PhoneNumber = "801-555-0909" },
    //        new Customer { Id = 10, Name = "Wacker Roland", City = "Chicago", PhoneNumber = "312-555-1111" },
    //        new Customer { Id = 11, Name = "Krschne Peter", City = "Miami", PhoneNumber = "305-555-1212" },
    //        new Customer { Id = 12, Name = "Edwards John", City = "Las Vegas", PhoneNumber = "702-555-1313" },
    //        new Customer { Id = 13, Name = "Ludick Andre", City = "Memphis", PhoneNumber = "901-555-1414" },
    //        new Customer { Id = 14, Name = "Grilo Carlos", City = "Denver", PhoneNumber = "303-555-1515" },
    //        new Customer { Id = 15, Name = "Kupkova Helena", City = "Honolulu", PhoneNumber = "808-555-1616" },
    //        new Customer { Id = 16, Name = "Goldschmidt Daniel", City = "San Francisco", PhoneNumber = "415-555-1717" },
    //        new Customer { Id = 17, Name = "Bagel Jean", City = "Seattle", PhoneNumber = "206-555-1818" },
    //        new Customer { Id = 18, Name = "Autier Miconi Catherine", City = "Boston", PhoneNumber = "617-555-1919" },
    //        new Customer { Id = 19, Name = "Eggerer Alexander", City = "Los Angeles", PhoneNumber = "310-555-2020" },
    //        new Customer { Id = 20, Name = "Li George", City = "New York", PhoneNumber = "212-555-2121" });
    //    db.SaveChanges(); //save the database changes
    //}

    //if (!db.Orders.Any())
    //{
    //    db.Orders.AddRange(
    //new Order { Id = 101, OrderDate = DateTime.Parse("2025-09-01"), Name = "Wide World Importers", TotalAmount = 1240.50m },
    //new Order { Id = 102, OrderDate = DateTime.Parse("2025-09-02"), Name = "Tailspin Toys Wholesale", TotalAmount = 880.75m },
    //new Order { Id = 103, OrderDate = DateTime.Parse("2025-09-03"), Name = "Northwind Traders", TotalAmount = 1512.00m },
    //new Order { Id = 104, OrderDate = DateTime.Parse("2025-09-03"), Name = "Coho Winery", TotalAmount = 675.30m },
    //new Order { Id = 105, OrderDate = DateTime.Parse("2025-09-04"), Name = "Adventure Works Retail", TotalAmount = 2450.00m },
    //new Order { Id = 106, OrderDate = DateTime.Parse("2025-09-05"), Name = "Lucerne Publishing", TotalAmount = 1395.90m },
    //new Order { Id = 107, OrderDate = DateTime.Parse("2025-09-05"), Name = "Contoso Traders LLC", TotalAmount = 324.00m },
    //new Order { Id = 108, OrderDate = DateTime.Parse("2025-09-06"), Name = "Sal’s Auto Parts", TotalAmount = 798.25m },
    //new Order { Id = 109, OrderDate = DateTime.Parse("2025-09-07"), Name = "Woodgrove Bank", TotalAmount = 1920.60m },
    //new Order { Id = 110, OrderDate = DateTime.Parse("2025-09-07"), Name = "Blue Yonder Logistics", TotalAmount = 1102.40m },
    //new Order { Id = 111, OrderDate = DateTime.Parse("2025-09-08"), Name = "Margie's Travel", TotalAmount = 315.00m },
    //new Order { Id = 112, OrderDate = DateTime.Parse("2025-09-09"), Name = "Graphic Design Extraordinaire", TotalAmount = 143.75m },
    //new Order { Id = 113, OrderDate = DateTime.Parse("2025-09-09"), Name = "Fabrikam, Inc.", TotalAmount = 2289.00m },
    //new Order { Id = 114, OrderDate = DateTime.Parse("2025-09-10"), Name = "Northrop Grumman Solutions", TotalAmount = 1645.20m },
    //new Order { Id = 115, OrderDate = DateTime.Parse("2025-09-11"), Name = "Lucia’s Boutique", TotalAmount = 945.00m },
    //new Order { Id = 116, OrderDate = DateTime.Parse("2025-09-11"), Name = "Wingtip Toys", TotalAmount = 1380.00m },
    //new Order { Id = 117, OrderDate = DateTime.Parse("2025-09-12"), Name = "Trey Research Inc.", TotalAmount = 1267.80m },
    //new Order { Id = 118, OrderDate = DateTime.Parse("2025-09-13"), Name = "Proseware Supplies", TotalAmount = 799.90m },
    //new Order { Id = 119, OrderDate = DateTime.Parse("2025-09-13"), Name = "Humongous Insurance Co.", TotalAmount = 1580.45m },
    //new Order { Id = 120, OrderDate = DateTime.Parse("2025-09-14"), Name = "Bedecs Anna", TotalAmount = 234.60m }
    //);
    //    db.SaveChanges(); //save the database changes
    //}
//}
app.MapControllers();
app.Run(); //starts listening for requests