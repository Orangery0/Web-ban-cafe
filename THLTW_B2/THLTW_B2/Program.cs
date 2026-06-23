using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using THLTW_B2.DataAccess;
using THLTW_B2.Repositories;
using THLTW_B2.Data;
using THLTW_B2.Models;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình kết nối Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ĐÃ SỬA: Thay IdentityUser thành ApplicationUser
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme, options =>
{
    options.CookieManager = new THLTW_B2.Filters.PortBasedCookieManager();
});
builder.Services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(IdentityConstants.ExternalScheme, options =>
{
    options.CookieManager = new THLTW_B2.Filters.PortBasedCookieManager();
});
builder.Services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(IdentityConstants.TwoFactorUserIdScheme, options =>
{
    options.CookieManager = new THLTW_B2.Filters.PortBasedCookieManager();
});
builder.Services.Configure<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions>(IdentityConstants.TwoFactorRememberMeScheme, options =>
{
    options.CookieManager = new THLTW_B2.Filters.PortBasedCookieManager();
});

builder.Services.AddRazorPages();

// Đăng ký các repositories
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

// Cấu hình session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Thêm MVC vào dự án và đăng ký PortAuthorizationFilter toàn cục
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<THLTW_B2.Filters.PortAuthorizationFilter>();
});

var app = builder.Build();

// Seed dữ liệu mặc định và tự động migrate database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();

        // Remove old electronic categories if they exist
        var oldCats = context.Categories.Where(c => c.Name == "Điện thoại" || c.Name == "Laptop" || c.Name == "Phụ kiện").ToList();
        if (oldCats.Any())
        {
            context.Categories.RemoveRange(oldCats);
            context.SaveChanges();
        }

        var cafeMay = context.Categories.FirstOrDefault(c => c.Name == "Cà phê máy");
        if (cafeMay == null)
        {
            cafeMay = new Category { Name = "Cà phê máy" };
            context.Categories.Add(cafeMay);
        }

        var traOLong = context.Categories.FirstOrDefault(c => c.Name == "Trà Ô Long đặc sản");
        if (traOLong == null)
        {
            traOLong = new Category { Name = "Trà Ô Long đặc sản" };
            context.Categories.Add(traOLong);
        }

        var daXay = context.Categories.FirstOrDefault(c => c.Name == "Đá xay & Sinh tố");
        if (daXay == null)
        {
            daXay = new Category { Name = "Đá xay & Sinh tố" };
            context.Categories.Add(daXay);
        }

        var banhNgot = context.Categories.FirstOrDefault(c => c.Name == "Bánh ngọt");
        if (banhNgot == null)
        {
            banhNgot = new Category { Name = "Bánh ngọt" };
            context.Categories.Add(banhNgot);
        }

        context.SaveChanges();

        // Seed 12 signature Phê La products if they don't already exist
        var seedProducts = new List<Product>
        {
            new Product
            {
                Name = "Trà Ô Long Sữa Phê La",
                Price = 55000,
                Description = "Vị Ô Long đặc sản đậm đà quyện với sữa béo ngậy tạo nên hương vị đặc trưng quyến rũ.",
                ImageUrl = "https://images.unsplash.com/photo-1576092768241-dec231879fc3?auto=format&fit=crop&q=80&w=600",
                CategoryId = traOLong.Id
            },
            new Product
            {
                Name = "Ô Long Nhài Đậm Vị",
                Price = 60000,
                Description = "Sự hòa quyện tuyệt vời của những búp trà Ô Long hảo hạng tuyển chọn kỹ lưỡng cùng hương nhài thơm dịu.",
                ImageUrl = "https://images.unsplash.com/photo-1595981267035-7b04ca84a82d?auto=format&fit=crop&q=80&w=600",
                CategoryId = traOLong.Id
            },
            new Product
            {
                Name = "Syrah Phê La",
                Price = 55000,
                Description = "Trà Ô Long đặc sản đậm vị kết hợp nước cốt hoa Hibiscus đỏ rực tạo nên vị chua nhẹ thanh mát đầy ngọt ngào.",
                ImageUrl = "https://images.unsplash.com/photo-1556679343-c7306c1976bc?auto=format&fit=crop&q=80&w=600",
                CategoryId = traOLong.Id
            },
            new Product
            {
                Name = "Trà Ô Long Khói B'Lao",
                Price = 65000,
                Description = "Trà sữa Ô Long hương gạo rang nồng nàn thơm béo, đậm vị trà nguyên bản của núi rừng.",
                ImageUrl = "https://images.unsplash.com/photo-1544787219-7f47ccb76574?auto=format&fit=crop&q=80&w=600",
                CategoryId = traOLong.Id
            },
            new Product
            {
                Name = "Trà Ô Long Mây",
                Price = 60000,
                Description = "Sự kết hợp hoàn hảo giữa trà ô long sữa đậm vị truyền thống cùng lớp kem trứng bông mịn béo ngậy ngọt ngào.",
                ImageUrl = "https://images.unsplash.com/photo-1507133750040-4a8f57021571?auto=format&fit=crop&q=80&w=600",
                CategoryId = traOLong.Id
            },
            new Product
            {
                Name = "Cà Phê Trứng Cát",
                Price = 65000,
                Description = "Cà phê Robusta thơm nồng kết hợp lớp kem trứng béo mịn đánh bông bông ngọt dịu ấm nồng.",
                ImageUrl = "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?auto=format&fit=crop&q=80&w=600",
                CategoryId = cafeMay.Id
            },
            new Product
            {
                Name = "Cà Phê Đen Đá",
                Price = 35000,
                Description = "Cà phê Robusta rang đậm truyền thống mang đến hương vị đắng thanh và mạnh mẽ cho ngày mới tỉnh táo.",
                ImageUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93?auto=format&fit=crop&q=80&w=600",
                CategoryId = cafeMay.Id
            },
            new Product
            {
                Name = "Cà Phê Sữa Đá Phê La",
                Price = 40000,
                Description = "Sự kết hợp hoàn hảo giữa cà phê espresso thơm nồng và sữa đặc cao cấp béo ngậy nguyên bản.",
                ImageUrl = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?auto=format&fit=crop&q=80&w=600",
                CategoryId = cafeMay.Id
            },
            new Product
            {
                Name = "Cà Phê Muối Phê La",
                Price = 45000,
                Description = "Vị đậm espresso hòa lớp kem muối mặn béo ngậy mượt mà tạo nên trải nghiệm cà phê độc đáo và cuốn hút.",
                ImageUrl = "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?auto=format&fit=crop&q=80&w=600",
                CategoryId = cafeMay.Id
            },
            new Product
            {
                Name = "Matcha Đá Xay Kem Béo",
                Price = 65000,
                Description = "Bột trà xanh Nhật Bản cao cấp xay mịn cùng sữa béo thơm và lớp kem tươi whipping mịn màng mát lạnh.",
                ImageUrl = "https://images.unsplash.com/photo-1536256263959-770b48d82b0a?auto=format&fit=crop&q=80&w=600",
                CategoryId = daXay.Id
            },
            new Product
            {
                Name = "Bánh Sừng Bò Croissant",
                Price = 30000,
                Description = "Bánh croissant ngàn lớp nướng vàng ruộm thơm lừng bơ Pháp, ăn kèm cực kỳ hợp với cà phê sữa nóng.",
                ImageUrl = "https://images.unsplash.com/photo-1555507036-ab1f4038808a?auto=format&fit=crop&q=80&w=600",
                CategoryId = banhNgot.Id
            },
            new Product
            {
                Name = "Bánh Croissant Trứng Muối Chảy",
                Price = 35000,
                Description = "Vỏ ngàn lớp giòn rụm kết hợp nhân sốt kem trứng muối tan chảy béo ngậy, ngọt dịu hoàn hảo.",
                ImageUrl = "https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&q=80&w=600",
                CategoryId = banhNgot.Id
            }
        };

        foreach (var p in seedProducts)
        {
            if (!context.Products.Any(prod => prod.Name == p.Name))
            {
                context.Products.Add(p);
            }
        }
        context.SaveChanges();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error seeding data: {ex.Message}");
    }
}

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Session phải trước Authorization

// ĐÃ SỬA: Authentication (Xác thực) bắt buộc phải nằm trước Authorization (Phân quyền)
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Cấu hình routing mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();