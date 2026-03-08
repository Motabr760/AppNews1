using AppNews1.Models;

namespace AppNews1.Pages;

public partial class NewsDetailPage : ContentPage
{
    public NewsDetailPage(Article article)
    {
        InitializeComponent();

        NewsImage.Source = article.image;
        NewsTitle.Text = article.title;

        NewsContent.Text = string.IsNullOrEmpty(article.content) ? article.description : article.content;

        if (!string.IsNullOrEmpty(article.url))
            NewsContent.Text += $"\n\nRead full article: {article.url}";
    }
}