using AppNews1.Models;
using AppNews1.Services;
using System.Collections.ObjectModel;

namespace AppNews1.Pages;

public partial class NewsListPage : ContentPage
{
    public ObservableCollection<Article> ArticleList { get; set; } = new ObservableCollection<Article>();
    private readonly string categoryName;

    public NewsListPage(string categoryName)
    {
        InitializeComponent();

        this.categoryName = categoryName;
        Title = categoryName;

        CvNews.ItemsSource = ArticleList;

        _ = LoadArticlesAsync();
    }

    private async Task LoadArticlesAsync()
    {
        var apiService = new ApiService();
        var newsRoot = await apiService.GetNews(categoryName);

        ArticleList.Clear();

        if (newsRoot?.Articles != null)
        {
            foreach (var article in newsRoot.Articles)
            {
                ArticleList.Add(article);
            }
        }
    }

    private async void CvNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        var selectedArticle = e.CurrentSelection.First() as Article;
        CvNews.SelectedItem = null;

        if (selectedArticle != null)
        {
            await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
        }
    }
}