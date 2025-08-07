using TextAnalyticsTool.Extensions;

Console.WriteLine("==== TEXT ANALYTICS TOOL ====");
Console.WriteLine("Metni giriniz");
string? input = Console.ReadLine();

Console.WriteLine($"\nKelime Sayısı: {input.WordCount()}");
Console.WriteLine($"Cümle Sayısı: {input.SentenceCount()}");
Console.WriteLine($"En Uzun Kelime: {input.LongestWord()}");
Console.WriteLine($"En Kısa Kelime: {input.ShortestWord()}");
Console.WriteLine($"Ortalama Kelime Uzunluğu: {input.AverageWordLength(): F2}");
Console.WriteLine($"Temizleniş Metin: {input.CleanText()}");

Console.WriteLine("\nEn Sık Geçen 5 Kelime: ");
var topWords = input.MostFrequentWords(5);

foreach (var wf in topWords)
{
    Console.WriteLine($"- {wf.Word}: {wf.Count} kez");
}

Console.WriteLine("\n---- Analiz Tamamlandı ----");
