
namespace TextAnalyticsTool.Models
{
    public class WordFrequency
    {
        public string Word { get; set; }
        public int Count { get; set; }

        public override string ToString()
        {
            return $"{Word}: {Count}";
        }
    }
}