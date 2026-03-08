using AppNews1.Models;
using AppNews1.Services;
using System.Collections.ObjectModel;

namespace AppNews1.Pages;

public partial class NewsHomePage : ContentPage
{
    public List<Category> CategoryList { get; set; }
    public ObservableCollection<Article> ArticleList { get; set; } = new ObservableCollection<Article>();

    public NewsHomePage()
    {
        InitializeComponent();

        // Categories
        CategoryList = new List<Category>()
        {
            new Category(){ Name = "World", ImageUrl = "world.png"},
            new Category(){ Name = "Nation", ImageUrl = "nation.png"},
            new Category(){ Name = "Business", ImageUrl = "business.png"},
            new Category(){ Name = "Technology", ImageUrl = "technology.png"},
            new Category(){ Name = "Entertainment", ImageUrl = "entertainment.png"},
            new Category(){ Name = "Sports", ImageUrl = "sports.png"},
            new Category(){ Name = "Science", ImageUrl = "science.png"},
            new Category(){ Name = "Health", ImageUrl = "health.png"},
        };
        CvCategories.ItemsSource = CategoryList;

        // Articles
        CvArticles.ItemsSource = ArticleList;

        _ = LoadArticlesAsync(); // Load default feed
    }

    private async Task LoadArticlesAsync()
    {
        try
        {
            var apiService = new ApiService();
            var newsRoot = await apiService.GetNews("world"); // Default category to show feed

            ArticleList.Clear();
            if (newsRoot?.Articles != null)
            {
                foreach (var article in newsRoot.Articles)
                {
                    ArticleList.Add(article);
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Failed to load articles: " + ex.Message, "OK");
        }
    }

    // Tap on a category ? open NewsListPage
    private async void CvCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var category = e.CurrentSelection.FirstOrDefault() as Category;
        if (category == null) return;

        await Navigation.PushAsync(new NewsListPage(category.Name));
        CvCategories.SelectedItem = null;
    }

    // Tap on an article ? open NewsDetailPage
    private async void CvArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var article = e.CurrentSelection.FirstOrDefault() as Article;
        if (article == null) return;

        await Navigation.PushAsync(new NewsDetailPage(article));
        CvArticles.SelectedItem = null;
    }
}