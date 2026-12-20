using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudVisualization.WordWorker.Abstraction
{
    public interface IWordFrequencyCounter
    {
        IEnumerable<WordFrequency> CountAndFilter(IEnumerable<string> words);
    }
}
